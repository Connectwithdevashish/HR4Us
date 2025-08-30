using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace HR4Us.AuthApi.Model;

[Index(nameof(Email), IsUnique = true, Name = "IX_User_Email")]
public class User
{
    [Key]
    public int Key { get; set; }
    [Required]
    public string Email { get; set; }
    [Required]
    public string Firstname { get; set; }
    [Required]
    public string Lastname { get; set; }
    [Required]
    [MinLength(3)]
    public string Password { get; set; }
    public ICollection<UserRole> UserRole { get; set; }
    public ICollection<Client> Clients { get; set; }
}
