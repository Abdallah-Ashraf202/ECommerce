namespace ECommerce.Models;

using System.ComponentModel.DataAnnotations;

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

    [Required(ErrorMessage = "Username is required.")]
    [StringLength(50, MinimumLength = 3, ErrorMessage = "Username must be between 3 and 50 characters.")]
    public required String Username { get; set; }

    [Required(ErrorMessage = "Password is required.")]
    [StringLength(255, MinimumLength = 6, ErrorMessage = "Password must be at least 6 characters.")]
    public required String Password { get; set; }

    [Required(ErrorMessage = "Email is required.")]
    [EmailAddress(ErrorMessage = "Invalid email format.")]
    [StringLength(100)]
    public required String Email { get; set; }

    public bool IsEmailVerified { get; set; }

    public String? VerificationToken { get; set; }

    [Required]
    [EnumDataType(typeof(UserRole), ErrorMessage = "Invalid role.")]
    public UserRole Role { get; set; }

    [Required]
    [EnumDataType(typeof(UserGender), ErrorMessage = "Invalid gender.")]
    public UserGender Gender { get; set; }

    public virtual Cart? Cart { get; set; }
    public virtual List<Order> Orders { get; set; } = new();

}
