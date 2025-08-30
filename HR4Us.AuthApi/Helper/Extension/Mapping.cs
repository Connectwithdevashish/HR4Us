using HR4Us.AuthApi.Dtos;
using HR4Us.AuthApi.Model;

namespace HR4Us.AuthApi.Helper.Extension;

public static class Mapping
{
    public static User ToUserEntity(this RegisterDto registerDto)
    {
        return new User
        {
            Firstname = registerDto.FirstName,
            Lastname = registerDto.LastName,
            Email = registerDto.Email,
            Password = BCrypt.Net.BCrypt.HashPassword(registerDto.Password),
            UserRole = new List<UserRole>
            {
                new UserRole{
                    Role = new Role(){
                        Name = registerDto.Role,
                        Description = "Something to Describe"
                    },
                }
            },
            Clients = new List<Client>()
            {
                new Client{
                    ClientId = Guid.NewGuid().ToString(),
                    Name = registerDto.Client,
                    ClientUrl = $"{registerDto.Client}.WhatsUp"
                }
            }
        };
    }

    public static GetProfileDto ToGetProfileDto(this User userData){
        return new GetProfileDto()
            {
                Email = userData.Email,
                Firstname = userData.Firstname,
                Lastname = userData.Lastname,
                Password = userData.Password,
                Role = userData.UserRole.Select(x => x.Role),
                Client = userData.Clients.Select(x => x.Name).ToList(),
            };
    }

    public static RegisterDto ToRegisterDto(this User user)
    {
        return new RegisterDto
        {
            FirstName = user.Firstname,
            LastName = user.Lastname,
            Email = user.Email,
            Password = user.Password,
            Role = user.UserRole.FirstOrDefault()?.Role?.Name ?? "student"
        };
    }

    public static User ToUpdateUserProfile(this UserProfileUpdateDto userProfile){
        return new User
        {
            Email = userProfile.Email,
            Firstname = userProfile.Firstname,
            Lastname = userProfile.Lastname,
            Password = BCrypt.Net.BCrypt.HashPassword(userProfile.Password)
        };
    }
}
