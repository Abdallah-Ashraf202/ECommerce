using ECommerce.Models;
using Microsoft.EntityFrameworkCore;
namespace ECommerce.Services;
using ECommerce.DTOs;
using ECommerce.Models.Users;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;
using System.IdentityModel.Tokens.Jwt;
//using BCrypt.Net;
using System.Net;
using System.Net.Mail;
using System.Security.Claims;
using BCryptLib = BCrypt.Net.BCrypt;
using Microsoft.IdentityModel.Tokens;
using System.Text;

public class UsersService
{
    private readonly ECommerceContext _context;
    private readonly IConfiguration _config;

    public UsersService(ECommerceContext context, IConfiguration config)
    {
        _context = context;
        _config = config;
    }

    public async Task<User> GetUserByIdAsync(int id)
    {
        return await _context.Users.FindAsync(id);
    }

    public async Task<IEnumerable<User>> GetAllUsersAsync()
    {
        //return await _context.Users.ToListAsync();
        return await _context.Users.ToListAsync();
    }


    public async Task<User?> GetById(int id)
    {
        return await _context.Users.FindAsync(id);
    }


    public async Task<User> CreateUserAsync(User user)
    {
        user.Password = BCrypt.Net.BCrypt.HashPassword(user.Password);
        _context.Users.Add(user);
        await _context.SaveChangesAsync();
        return user;
    }


    public async Task<User> UpdateUserAsync(User user)
    {
        //if (id != user.Id)
        //{
        //    return BadRequest();
        //}
        _context.Entry(user).State = EntityState.Modified;
        await _context.SaveChangesAsync();
        return user;
    }

    public async Task<bool> DeleteUserAsync(int id)
    {
        var user = await _context.Users.FindAsync(id);
        if (user != null)
        {
            _context.Users.Remove(user);
            await _context.SaveChangesAsync();
            return true;
        }

        
        return false;
    }
 
    public async Task<User> RegisterUser (UserRegisterRequestDTO userRegisterDTO) 
    {
        var existingUser = await _context.Users.FirstOrDefaultAsync(u => u.Email == userRegisterDTO.Email);
        if(existingUser != null)
        {
            throw new Exception("Email already in use.");
        }
        userRegisterDTO.Password = BCrypt.Net.BCrypt.HashPassword(userRegisterDTO.Password);
        var user = new User
        {
            Username = userRegisterDTO.Username!,
            Email = userRegisterDTO.Email!,
            Password = userRegisterDTO.Password,
            Role = userRegisterDTO.Role,
            Gender = userRegisterDTO.Gender
        };

        // Create the unique verification token
        user.VerificationToken = Guid.NewGuid().ToString();
        

        _context.Users.Add(user);
        await _context.SaveChangesAsync();
        return user;
        //try
        //{
        //    // Send the Email (Logic below)
        //    await SendVerificationEmail(user.Email, user.VerificationToken);
        //    return Ok("User registered successfully! Please check your email to verify your account.");
        //}
        //catch (Exception ex)
        //{
        //    // If email fails, we don't want to crash the registration since the user is already in the DB
        //    return Ok(new
        //    {
        //        message = "User registered successfully, but verification email failed.",
        //        error = ex.Message
        //    });
        //}
    }


    public async Task SendVerificationEmail(string email, string token)
    {
        var verificationLink = $"http://localhost:5262/api/user/verify?token={token}";

        // === DEV MODE: Print the link to the console instead of sending a real email ===
        //Console.WriteLine("========================================");
        //Console.WriteLine($"📧 VERIFICATION EMAIL for: {email}");
        //Console.WriteLine($"🔗 Click this link to verify: {verificationLink}");
        //Console.WriteLine("========================================");

         //=== PRODUCTION MODE: Uncomment this block when you have a working SMTP server ===
        //var smtpSettings = _config.GetSection("Smtp");
        //var message = new MailMessage(smtpSettings["SenderEmail"]!, email)
        //{
        //    Subject = "Verify your email",
        //    Body = $"<h3>Welcome!</h3><p>Please click the link below to verify your account:</p><a href='{verificationLink}'>Verify Email</a>",
        //    IsBodyHtml = true
        //};
        //using var client = new SmtpClient(smtpSettings["Server"]!, int.Parse(smtpSettings["Port"]!))
        //{
        //    Credentials = new NetworkCredential(smtpSettings["Username"], smtpSettings["Password"]),
        //    EnableSsl = bool.Parse(smtpSettings["EnableSsl"]!)
        //};
        //await client.SendMailAsync(message);

        await Task.CompletedTask; // keeps the method async-compatible
    }

    public async Task<User> GetUserByToken(string token)
    {
        var user = await _context.Users.FirstOrDefaultAsync(u => u.VerificationToken == token);
        if (user == null) throw new KeyNotFoundException($"User {token} not found.");
        return user;
    }

    public async Task<bool> VerifyEmailAsync(User user)
    {
        //var user = await _context.Users.FirstOrDefaultAsync(u => u.VerificationToken == token);
        //if (user == null)
        //    return false;
        try
        {
            user.IsEmailVerified = true;
            user.VerificationToken = null; // Clear the token so it can't be reused
            await _context.SaveChangesAsync();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error verifying email for user {user.Email}: {ex.Message}");
            return false;
        }
        return true;
    }
    public async Task<User> Login(UserLoginRequestDTO LoginRequestDTO)
    {
        // 1. Find the user by email
        var user = _context.Users.FirstOrDefault(u => u.Email == LoginRequestDTO.Email);

        // 2. Check if user exists AND verify the hashed password
        // BCrypt.Verify(PlainPassword, HashedPasswordFromDB)


        if (user == null || !BCrypt.Net.BCrypt.Verify(LoginRequestDTO.Password, user.Password))
        {
            throw new UnauthorizedAccessException("Wrong email or password!");
        }
        if (!user.IsEmailVerified)
        {
            throw new InvalidOperationException("Please verify your email before logging in.");
        }
        return user;
    }
    public async Task <string> CreateToken(UserLoginRequestDTO LoginRequestDTO)
    {
        var user = _context.Users.FirstOrDefault(u => u.Email == LoginRequestDTO.Email);

        var claims = new List<Claim>{
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Name,user.Username),
                new Claim(ClaimTypes.Email,user.Email),
                new Claim(ClaimTypes.Role,user.Role.ToString())
            };

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]!));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var token = new JwtSecurityToken(
            issuer: _config["Jwt:Issuer"],
            audience: _config["Jwt:Audience"],
            claims: claims,
            expires: DateTime.Now.AddDays(1),
            signingCredentials: creds
        );
        return new JwtSecurityTokenHandler().WriteToken(token);
    }




}
