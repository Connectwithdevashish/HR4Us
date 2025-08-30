using System.Collections;
using HR4Us.AuthApi.Model;

namespace HR4Us.AuthApi.Dtos;

public class GetProfileDto
{
    public string Email { get; set; }
    public string Firstname { get; set; }
    public string Lastname { get; set; }
    public string Password { get; set; }
    public IEnumerable<Role> Role { get; set; }
    public IEnumerable<string> Client { get; set; }
}
