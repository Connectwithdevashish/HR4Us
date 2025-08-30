using HR4Us.AuthApi.Context;
using HR4Us.AuthApi.Helper.HandleException;
using HR4Us.AuthApi.Service;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using Serilog;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddExceptionHandler<GlobalException>();
builder.Services.AddProblemDetails();

var logPath = builder.Configuration["Logging:Logpath:Path"];

if (string.IsNullOrEmpty(logPath))
{
    logPath = Path.Combine(AppContext.BaseDirectory, "logs", "Auth_Log-.txt");
}
var logDirectory = Path.GetDirectoryName(logPath);
if (logDirectory is not null)
{
    Directory.CreateDirectory(logDirectory);
}
else
{
    logDirectory = Path.Combine(AppContext.BaseDirectory, "logs");
    Directory.CreateDirectory(logDirectory);
    logPath = Path.Combine(logDirectory, Path.GetFileName(logPath));
}

var logger = new LoggerConfiguration()
    .MinimumLevel.Warning()
    .MinimumLevel.Override("Microsoft", Serilog.Events.LogEventLevel.Warning)
    .Enrich.FromLogContext()
    .WriteTo.File(logPath,
        rollingInterval: RollingInterval.Day,
        rollOnFileSizeLimit: true,
        retainedFileCountLimit: 7,
        outputTemplate: "{Timestamp:yyyy-MM-dd HH:mm:ss} [{Level:u3}] {Message:lj}{NewLine}{Exception}")
        .CreateLogger();

builder.Logging.AddSerilog(logger);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddEndpointsApiExplorer();

builder.Services.AddControllers();
builder.Services.AddDbContext<ApplicationDbContext>(x => x.UseSqlServer(
    builder.Configuration.GetConnectionString("jwtData")
));
builder.Services.AddHostedService<KeyRotationServices>();

builder.Services.AddSwaggerGen(option =>
{
    option.SwaggerDoc(
        "v1", new Microsoft.OpenApi.Models.OpenApiInfo()
        {
            Title = "Auth_Api",
            Version = "V1"
        }
    );

    option.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme()
    {
        Type = SecuritySchemeType.ApiKey,
        Name = "Authorization",
        Scheme = "Bearer",
        BearerFormat = "Jwt",
        In = ParameterLocation.Header,
        Description = "Add token after \"Bearer\" with space"
    });

    option.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme{
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});

builder.Services.AddAuthentication(option =>
{
    option.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    option.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
}).AddJwtBearer(option =>
{
    option.TokenValidationParameters = new TokenValidationParameters()
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = builder.Configuration["Credential:issuer"],
        ValidAudience = builder.Configuration["Credential:audience"],
        IssuerSigningKeyResolver = (token, securityToken, kid, parameter) =>
        {
            var http = new HttpClient();
            var response = http.GetAsync(
                $"{builder.Configuration["Credential:issuer"]}/.well-known/jwks.json").Result;

            if (!response.IsSuccessStatusCode)
            {
                return Enumerable.Empty<SecurityKey>();
            }
            var jwks = response.Content.ReadAsStringAsync().Result;
            var key = new JsonWebKeySet(jwks);

            return key.Keys;
        }
    };
});

var app = builder.Build();

app.UseExceptionHandler();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

using (var scope = app.Services.CreateAsyncScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    if (db.Database.GetPendingMigrations().Count() > 0)
    {
        await db.Database.MigrateAsync();
    }
    else
    {
        await db.Database.EnsureCreatedAsync();
    }
}

app.Run();
