namespace ECommerce.Models.Users;

public class UserRegisterRequestDTO
{
    public string? Username { get; set; }
    public string? Email { get; set; }
    public string? Password { get; set; }
    public UserRole Role { get; set; }
    public UserGender Gender { get; set; }
}
