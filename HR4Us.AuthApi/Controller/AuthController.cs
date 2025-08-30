using System.Buffers.Text;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using HR4Us.AuthApi.Context;
using HR4Us.AuthApi.Dtos;
using HR4Us.AuthApi.Helper.HandleException;
using HR4Us.AuthApi.Model;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

namespace HR4Us.AuthApi.Controller
{
    [Route("api/authApi")]
    [ApiController]
    public class AuthController(ApplicationDbContext db,
        IConfiguration configuration) : ControllerBase
    {
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto loginDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest("Details arent vaild");
            }

            var user = await db.Users.Include(x => x.UserRole)
                .ThenInclude(x => x.Role)
                .FirstOrDefaultAsync(
                    x => x.Email.ToLower() == loginDto.Email.ToLower());

            if (user == null) return Unauthorized("Not able to find user associated with this email");

            var isPasswordAuthenticated = BCrypt.Net.BCrypt.Verify(loginDto.Password,
                user.Password);

            if (!isPasswordAuthenticated) return Unauthorized("Invalid credentials");

            var clientMachine = await db.Clients.FirstOrDefaultAsync(
                x => x.Name == loginDto.ClientName);

            if (clientMachine == null) return Conflict("Invalid Client information");

            string token = await GenrateJwtToken(user, clientMachine);

            return Ok(token);
        }

        private async Task<string> GenrateJwtToken(User user, Client clientMachine)
        {
            var signingKeyData = await db.SigningKeys.FirstOrDefaultAsync(
                x => x.IsActive);

            if (signingKeyData == null) throw new ControllerException("Signing key is not active or available");

            var rsa = RSA.Create();

            var privateKeyByte = Convert.FromBase64String(signingKeyData.PrivateKey);

            rsa.ImportRSAPrivateKey(privateKeyByte, out _);

            var rsaSecurityKey = new RsaSecurityKey(rsa)
            {
                KeyId = signingKeyData.KeyId
            };

            var cred = new SigningCredentials(rsaSecurityKey, SecurityAlgorithms.RsaSha256);

            var claims = new List<Claim>()
            {
                new Claim(JwtRegisteredClaimNames.Sub, user.Key.ToString()),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Name, user.Firstname),
                new Claim(ClaimTypes.NameIdentifier, user.Email)
            };

            var securityToken = new JwtSecurityToken(
                issuer: configuration["Credential:issuer"],
                audience: configuration["Credential:audience"],
                claims: claims,
                signingCredentials: cred,
                expires: DateTime.UtcNow.AddHours(1)
            );

            var tokenHandler = new JwtSecurityTokenHandler();

            return tokenHandler.WriteToken(securityToken);
        }
    }
}
