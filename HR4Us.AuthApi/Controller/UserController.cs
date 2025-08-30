using BCrypt.Net;
using HR4Us.AuthApi.Context;
using HR4Us.AuthApi.Dtos;
using HR4Us.AuthApi.Helper.Extension;
using HR4Us.AuthApi.Helper.HandleException;
using HR4Us.AuthApi.Model;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HR4Us.AuthApi.Controller
{
    [Route("api/user")]
    [ApiController]
    public class UserController(ApplicationDbContext _db) : ControllerBase
    {
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterDto registerDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            if (await _db.Users.AnyAsync(x => x.Email.ToLower()
                    == registerDto.Email.ToLower()))
            {
                throw new ControllerException("Email is already in use");
            }

            var userRegistered = registerDto.ToUserEntity() ?? new User();

            _db.Users.Add(userRegistered);
            await _db.SaveChangesAsync();

            return Ok("User registered successfully");
        }

        [HttpGet("getProfile")]
        [Authorize]
        public async Task<IActionResult> GetProfile()
        {
            var userClaim = User.Claims.FirstOrDefault(
                x => x.Type == System.Security.Claims.ClaimTypes.Email);
            if (userClaim == null)
            {
                return Unauthorized("Invalid Email");
            }

            var userData = await _db.Users
                .AsNoTracking()
                .Include(x => x.Clients)
                .Include(x => x.UserRole)
                    .ThenInclude(x => x.Role)
                .FirstOrDefaultAsync(x => x.Email.ToLower() == userClaim.Value.ToLower());

            if (userData == null)
            {
                return NotFound("User not found");
            }

            var userDto = userData.ToGetProfileDto();

            return Ok(userDto);
        }

        [HttpPost("updateProfile")]
        [Authorize]
        public async Task<IActionResult> UpdateProfile([FromBody] UserProfileUpdateDto updateDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest("Details not valid");
            }

            var userClaim = User.Claims.FirstOrDefault(
                x => x.Type == System.Security.Claims.ClaimTypes.Email);

            if (userClaim == null)
            {
                return Unauthorized("Email not found");
            }

            var user = await _db.Users.FirstOrDefaultAsync(
                x => x.Email.ToLower() == userClaim.Value.ToLower());

            if (user == null)
            {
                return NotFound("User not found");
            }

            if (user.Email == updateDto.Email)
            {
                return Conflict("User alredy exist");
            }

            if (!string.IsNullOrEmpty(updateDto.Firstname) &&
                !string.IsNullOrEmpty(updateDto.Lastname) &&
                !string.IsNullOrEmpty(updateDto.Password))
            {
                return Ok(new User
                {
                    Email = updateDto.Email,
                    Firstname = updateDto.Firstname,
                    Lastname = updateDto.Lastname,
                    Password = BCrypt.Net.BCrypt.HashPassword(updateDto.Password),
                    UserRole = new List<UserRole>{
                        new UserRole{
                            Role = new Role{
                                Name = updateDto.Role
                            }
                        }
                    }
                });
            }
            else
            {
                return BadRequest("Details Empty, try again");
            }
        }
    }
}
