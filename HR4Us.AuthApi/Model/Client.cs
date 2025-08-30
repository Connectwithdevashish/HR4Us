using System.ComponentModel.DataAnnotations;

namespace HR4Us.AuthApi.Model;

public class Client
{
    [Key]
    public int Key { get; set; }
    [Required]
    public string ClientId { get; set; }

    [Required]
    public string Name { get; set; }
    public string ClientUrl { get; set; }
    public int UserId { get; set; }
    public User User { get; set; }
}
