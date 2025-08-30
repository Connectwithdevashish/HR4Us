using System.Security.Cryptography;
using HR4Us.AuthApi.Context;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;

namespace HR4Us.AuthApi.Controller
{
    [Route(".well-known")]
    [ApiController]
    public class JwksController(ApplicationDbContext db) : ControllerBase
    {
        [HttpGet("jwks.json")]
        public IActionResult GetJwks()
        {
            var activeKeys = db.SigningKeys.Where(x => x.IsActive);

            var jwks = new
            {
                keys = activeKeys.Select(z => new
                {
                    kty = "RSA",
                    use = "sig",
                    kid = z.KeyId,
                    alg = "RS256",
                    n = Base64UrlEncoder.Encode(GetModulus(z.PublicKey)),
                    e = Base64UrlEncoder.Encode(GetExponent(z.PublicKey))
                })
            };

            return Ok(jwks);
        }

        private static byte[] GetModulus(string publicKey)
        {
            using var rsa = RSA.Create();
            rsa.ImportRSAPublicKey(Convert.FromBase64String(publicKey), out _);
            var parameter = rsa.ExportParameters(false);

            //rsa.Dispose();

            if (parameter.Modulus == null) throw new InvalidOperationException("RSA paremeter cant be invalid");

            return parameter.Modulus;
        }

        private static byte[] GetExponent(string publicKey)
        {
            using var rsa = RSA.Create();
            rsa.ImportRSAPublicKey(Convert.FromBase64String(publicKey), out _);

            var parameter = rsa.ExportParameters(false);

            if (parameter.Exponent == null) throw new InvalidOperationException("RSA parameter cant be invalid");

            return parameter.Exponent;
        }
    }
}
