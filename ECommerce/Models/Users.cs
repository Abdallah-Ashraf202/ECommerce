namespace ECommerce.Models;

public enum UserRole
{
    Admin,
    User
}

public enum UserGender
{
    Male,
    Female
}


public class User
{
    public int Id { get; set; }

    public required String Username { get; set; }

    public required String Password { get; set; }

    public required String Email { get; set; }
    public bool IsEmailVerified { get; set; }

    public String? VerificationToken { get; set; }

    public UserRole Role { get; set; }

    public UserGender Gender { get; set; }

    public virtual Cart? Cart { get; set; }
    public virtual List<Order> Orders { get; set; } = new();

}
