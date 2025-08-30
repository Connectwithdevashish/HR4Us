using System.ComponentModel.DataAnnotations;

namespace HR4Us.AuthApi.Dtos;

public class UserProfileUpdateDto
{
    [Required]
    public string Email { get; set; } = string.Empty;
    [Required]
    public string Password { get; set; } = string.Empty;
    [Required]
    public string Firstname { get; set; } = string.Empty;
    public string Lastname { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
}
