
using System.Security.Cryptography;
using System.Timers;
using HR4Us.AuthApi.Context;
using HR4Us.AuthApi.Model;

namespace HR4Us.AuthApi.Service;

public class KeyRotationServices(IServiceProvider serviceProvider) : BackgroundService
{
    private readonly TimeSpan addTimeSpan = TimeSpan.FromDays(1);
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            await RotateKeysAsync();

            await Task.Delay(addTimeSpan, stoppingToken);
        }
    }

    private async Task RotateKeysAsync()
    {
        using (IServiceScope scope = serviceProvider.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            var activeKeys = db.SigningKeys.Where(x => x.IsActive);

            if (!activeKeys.Any())
            {
                await CreateKeysNow(db);
                return;
            }

            if (activeKeys.Any(x => x.Expired > DateTime.UtcNow.AddDays(7)))
            {
                foreach (var element in activeKeys)
                {
                    element.IsActive = false;
                }
                await db.SaveChangesAsync();

                await CreateKeysNow(db);
            }
            else{
                return;
            }
        }
    }

    private async Task CreateKeysNow(ApplicationDbContext db)
    {
        using (RSA newRsa = RSA.Create(2048))
        {
            var privateKey = Convert.ToBase64String(newRsa.ExportRSAPrivateKey());
            var publicKey = Convert.ToBase64String(newRsa.ExportRSAPublicKey());
            
            SigningKey newKey = new SigningKey
            {
                Created = DateTime.Today,
                Expired = DateTime.Now.AddDays(8),
                IsActive = true,
                KeyId = Guid.NewGuid().ToString(),
                PrivateKey = privateKey,
                PublicKey = publicKey
            };

            db.SigningKeys.Add(newKey);
            await db.SaveChangesAsync();
        }
    }
}
