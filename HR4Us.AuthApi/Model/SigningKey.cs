using System.ComponentModel.DataAnnotations;

namespace HR4Us.AuthApi.Model;

public class SigningKey
{
    [Key]
    public int Key { get; set; }
    [Required]
    public string KeyId { get; set; }
    [Required]
    public string PrivateKey { get; set; }
    [Required]
    public string PublicKey { get; set; }
    [Required]
    public DateTime Created { get; set; }
    [Required]
    public bool IsActive { get; set; }
    public DateTime Expired { get; set; }
}
