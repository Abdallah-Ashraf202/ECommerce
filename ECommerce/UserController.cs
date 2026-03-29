//using Microsoft.AspNetCore.Mvc;
//using Microsoft.EntityFrameworkCore;
//using MyProject2;
//using Microsoft.AspNetCore.Authorization; 
//using Microsoft.IdentityModel.Tokens;
//using System.IdentityModel.Tokens.Jwt;
//using System.Security.Claims;
//using System.Text;
//using System.Net;
//using System.Net.Mail;
//using System.Text.Json;
//namespace MyProject2.controllers;

//[ApiController]
//[Route("api/[controller]")]
//public class UserController : ControllerBase
//{
//    private readonly HttpClient _http;
//    private readonly loginContext _context;
//    private readonly IConfiguration _config; // Add IConfiguration to read appsettings
//    // private readonly user _userManager;
//    // private readonly user _signInManager;

//    public UserController(loginContext context, IConfiguration config, HttpClient http) 
//    {
//        _context = context;
//        _config = config;
//        _http = http;
//    }

//    [Authorize]
//    [HttpGet]
//    public async Task<ActionResult<IEnumerable<User>>> GetUsers()
//    {
//        return await _context.Users.ToListAsync();
//    }

//    [Authorize]
//    [HttpPost]
//    public ActionResult<User> CreateUser(User user)
//    {
//        _context.Users.Add(user);
//        _context.SaveChanges();
//        return CreatedAtAction(nameof(GetUsers), new { id = user.Id }, user);
//    }

//    [Authorize]
//    [HttpPut("{id}")]
//    public IActionResult UpdateUser(int id, User user)
//    {
//        if (id != user.Id)
//        {
//            return BadRequest();
//        }

//        _context.Entry(user).State = EntityState.Modified;
//        _context.SaveChanges();

//        return NoContent();
//    }

//    [Authorize(Roles = "Admin")]
//    [HttpDelete("{id}")]
//    public IActionResult DeleteUser(int id)
//    {
//        var user = _context.Users.Find(id);
//        if (user == null)
//        {
//            return NotFound();
//        }

//        _context.Users.Remove(user);
//        _context.SaveChanges();

//        return NoContent();
//    }   

//    [HttpGet("{id}")]
//    public async Task<ActionResult<User>> GetUser(int id)
//    {
//        var user = await _context.Users.FindAsync(id);
//        if (user == null)
//        {
//            return NotFound();
//        }
//        return user;
//    }
//    [HttpPost("register")]
//    public async Task<IActionResult> Register([FromBody] User user)
//    {   
//        var existingUser = _context.Users.FirstOrDefault(u => u.email == user.email);
//        if (existingUser != null)
//        {
//            return BadRequest("User already exists");
//        }
//        user.password = BCrypt.Net.BCrypt.HashPassword(user.password);
        
//        // Create the unique verification token
//        user.VerificationToken = Guid.NewGuid().ToString();
        
//        _context.Users.Add(user);
//        await _context.SaveChangesAsync();

//        try 
//        {
//            // Send the Email (Logic below)
//            await SendVerificationEmail(user.email, user.VerificationToken);
//            return Ok("User registered successfully! Please check your email to verify your account.");
//        }
//        catch (Exception ex)
//        {
//            // If email fails, we don't want to crash the registration since the user is already in the DB
//            return Ok(new { 
//                message = "User registered successfully, but verification email failed.", 
//                error = ex.Message 
//            });
//        }
//    }

//    public async Task SendVerificationEmail(string email, string token)
//    {
//        var verificationLink = $"http://localhost:5262/api/user/verify?token={token}";
        
//        // === DEV MODE: Print the link to the console instead of sending a real email ===
//        Console.WriteLine("========================================");
//        Console.WriteLine($"📧 VERIFICATION EMAIL for: {email}");
//        Console.WriteLine($"🔗 Click this link to verify: {verificationLink}");
//        Console.WriteLine("========================================");

//        // === PRODUCTION MODE: Uncomment this block when you have a working SMTP server ===
//        // var smtpSettings = _config.GetSection("Smtp");
//        // var message = new MailMessage(smtpSettings["SenderEmail"]!, email)
//        // {
//        //     Subject = "Verify your email",
//        //     Body = $"<h3>Welcome!</h3><p>Please click the link below to verify your account:</p><a href='{verificationLink}'>Verify Email</a>",
//        //     IsBodyHtml = true
//        // };
//        // using var client = new SmtpClient(smtpSettings["Server"]!, int.Parse(smtpSettings["Port"]!))
//        // {
//        //     Credentials = new NetworkCredential(smtpSettings["Username"], smtpSettings["Password"]),
//        //     EnableSsl = bool.Parse(smtpSettings["EnableSsl"]!)
//        // };
//        // await client.SendMailAsync(message);

//        await Task.CompletedTask; // keeps the method async-compatible
//    }

//    [HttpGet("verify")]
//    public async Task<ActionResult<User>> VerifyEmail(string token)
//    {
//        var user = await _context.Users.FirstOrDefaultAsync(u => u.VerificationToken == token);

//        if (user == null)
//        {
//            return BadRequest("Invalid or expired token.");
//        }

//        user.IsEmailVerified = true;
//        user.VerificationToken = null; // Clear the token so it can't be used again
//        await _context.SaveChangesAsync();

//        return Ok("Email verified! You can now log in.");
//    }



//    [HttpPost("login")]
//    public IActionResult Login([FromBody] LoginRequest request)
//    {
//        // 1. Find the user by email
//        var user = _context.Users.FirstOrDefault(u => u.email == request.Email);

//        // 2. Check if user exists AND verify the hashed password
//        // BCrypt.Verify(PlainPassword, HashedPasswordFromDB)
//        if (user == null || !BCrypt.Net.BCrypt.Verify(request.Password, user.password))
//        {
//            return Unauthorized("Wrong email or password!");
//        }

//        if(!user.IsEmailVerified)
//        {
//            return BadRequest("Please verify your email before logging in.");
//        }
        
//        // 3. GENERATE THE TOKEN
//        var token = CreateToken(user);
//        // 3. Success!
//        return Ok(new { 
//            message = "Success", 
//            token = token, // Return this string to the user!
//            userId = user.Id 
//        });
//    }

//    [Authorize]
//    [HttpGet("me")]
//    public async Task<ActionResult<User>> GetMe()
//    {
//        // 1. Get the User ID from the "Passport" (Token)
//        // The token contains the user's ID as a claim
//        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

//        if (string.IsNullOrEmpty(userId))
//        {
//            return Unauthorized("User ID not found in token");
//        }

//        // 2. Find the user in the database
//        var user = await _context.Users.FindAsync(int.Parse(userId));

//        if (user == null)
//        {
//            return NotFound("User not found");
//        }

//        return user;
//    }
//    private string CreateToken(User user){
//        var claims = new List<Claim>{
//            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
//            new Claim(ClaimTypes.Name,user.username),
//            new Claim(ClaimTypes.Email,user.email),
//            new Claim(ClaimTypes.Role,user.role.ToString())
//        };
        
//        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]!));
//        var creds = new SigningCredentials(key,SecurityAlgorithms.HmacSha256);
//        var token = new JwtSecurityToken(
//            issuer: _config["Jwt:Issuer"],
//            audience: _config["Jwt:Audience"],
//            claims: claims,
//            expires: DateTime.Now.AddDays(1),
//            signingCredentials: creds
//        );
//        return new JwtSecurityTokenHandler().WriteToken(token);
//    }
    
//    [Authorize]
//    [HttpPost("payment")]
//    // 1. Fixed return type
//    public async Task<IActionResult> CreatePayment(decimal amount) 
//    {
//        // 2. Generate the ID on the server, NOT from the client
//        var localTransactionId = Guid.NewGuid().ToString(); 

//        var payment = new Payment
//        {
//            Amount = amount,
//            TransactionId = localTransactionId,
//            Status = PaymentStatus.Pending,
//            PaymentDate = DateTime.UtcNow
//        };

//        _context.Payments.Add(payment);
//        await _context.SaveChangesAsync();
        
//        var request = new HttpRequestMessage(HttpMethod.Post, "https://webhook.site/79594816-8d64-4069-b7c8-a37ad7b00b1a");
//        request.Content = new StringContent(JsonSerializer.Serialize(new
//        {
//            amount = amount,
//            currency = "USD",
//            referenceId = localTransactionId // Tell the provider your local ID
//        }), Encoding.UTF8, "application/json");

//        var response = await _http.SendAsync(request);

//        // 3. Actually check if the provider accepted the request!
//        if (!response.IsSuccessStatusCode)
//        {
//            payment.Status = PaymentStatus.Failed;
//            await _context.SaveChangesAsync();
//            return BadRequest("Payment provider rejected the request.");
//        }

//        // 4. Fixed anonymous object syntax
//        return Ok(new { Id = payment.Id.ToString(), TransactionId = localTransactionId });
//    }

//    [HttpPost("webhook")]
//    public async Task<IActionResult> HandleWebhook([FromBody] PaymentWebhook data)
//    {
//        // 🚨 WARNING: IN A REAL APP, YOU MUST VERIFY THE REQUEST SIGNATURE HERE!

//        var payment = await _context.Payments
//            .FirstOrDefaultAsync(p => p.TransactionId == data.TransactionId);

//        if (payment != null)
//        {
//            payment.Status = data.Status;
//            await _context.SaveChangesAsync();
//        }
//        else 
//        {
//            // It's good practice to log if a webhook comes in for an unknown payment
//            return NotFound("Payment not found."); 
//        }

//        return Ok(); // Always return 200 OK so the provider knows you got the message
//    }


//}