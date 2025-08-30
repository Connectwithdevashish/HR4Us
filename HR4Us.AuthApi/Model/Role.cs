using System.ComponentModel.DataAnnotations;

namespace HR4Us.AuthApi.Model;

public class Role
{
    [Key]
    public int Key { get; set; }
    [Required]
    public string Name { get; set; }
    public string Description { get; set; }
    public ICollection<UserRole> UserRoles { get; set; }
}
