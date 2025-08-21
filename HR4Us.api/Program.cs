using HR4Us.api.ExceptionHandling;
using HR4Us.api.Repos.CustomerRepo;
using HR4Us.api.Services.CustomerServices;
using Microsoft.EntityFrameworkCore;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddExceptionHandler<GlobalExceptionHandleIExceptionHandler>();
builder.Services.AddProblemDetails();

var logPath = builder.Configuration["Logging:Logpath:Path"];
if (string.IsNullOrEmpty(logPath))
{
    logPath = Path.Combine(AppContext.BaseDirectory, "logs", "log-.txt");
}
var logDirectory = Path.GetDirectoryName(logPath);
if (!string.IsNullOrEmpty(logDirectory))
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
builder.Services.AddControllers();
builder.Services.AddDbContext<CustomerDbContext>(options => options.UseSqlServer(
    builder.Configuration.GetConnectionString("apicon")
    ));

builder.Services.AddTransient<GlobalExceptionHandleIMiddleware>();

builder.Services.AddScoped<ICustomerRepo, CustomerRepo>();
builder.Services.AddScoped<ICustomerService, CustomerService>();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

app.UseMiddleware<GlobalExceptionHandleIMiddleware>();

app.UseExceptionHandler();
// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.MapControllers();

app.Run();
