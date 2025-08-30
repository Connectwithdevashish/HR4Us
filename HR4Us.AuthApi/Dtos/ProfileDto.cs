namespace HR4Us.AuthApi.Dtos;

public class ProfileDto
{
    public int Key { get; set; }
    public string Email { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public List<string> Role { get; set; }
}
