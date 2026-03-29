using ECommerce.DTOs;
using ECommerce.Models;
using ECommerce.Models.Users;
using ECommerce.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace ECommerce.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {

        private readonly UsersService _userService;

        public UsersController(UsersService userService)
        {
            _userService = userService;
        }
        // GET: api/<UsersController>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<User>>> GetAllUsers()
        {
            var Users = await _userService.GetAllUsersAsync();
            return Ok(Users);
        }


        // GET api/<UsersController>/5
        [Authorize(Roles = "Admin")] // Only Admins can access this endpoint
        [HttpGet("{id}")]
        public async Task<ActionResult<User>> GetById(int id)
        {
            var User = await _userService.GetById(id);
            return Ok(User);
        }

        // POST api/<UsersController>
        [HttpPost]
        public async Task<ActionResult> CreateUser([FromBody] User user)
        {
            var createdUser = await _userService.CreateUserAsync(user);
            return Ok(createdUser);
        }

        // PUT api/<UsersController>/5
        [HttpPut]
        public async Task<ActionResult<User>> UpdateUserAsync([FromBody] User user)
        {
            var UpdatedUser = await _userService.UpdateUserAsync(user);
            return Ok(UpdatedUser);
        }

        // DELETE api/<UsersController>/5
        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            var UserExists = await _userService.DeleteUserAsync(id);
            if (UserExists)
            {
                return Ok();
            }

            return NotFound();
        }

        [HttpPost("register")]
        public async Task<ActionResult> Register([FromBody] UserRegisterRequestDTO user)
        {
            var createdUser = await _userService.RegisterUser(user);
            try
            {
                // Send the Email (Logic below)
                await _userService.SendVerificationEmail(createdUser.Email, createdUser.VerificationToken!);
                return Ok($"User registered successfully! Please check your email to verify your account.{createdUser.VerificationToken}");
            }
            catch (Exception ex)
            {
                // If email fails, we don't want to crash the registration since the user is already in the DB
                return Ok(new
                {
                    message = "User registered successfully, but verification email failed.",
                    error = ex.Message
                });
            }
            //return Ok(createdUser);
        }


        [HttpGet("verify")]
        public async Task<IActionResult> VerifyEmail([FromQuery] string token)
        {
            var user = await _userService.GetUserByToken(token);

            if (user == null)
                return BadRequest("Invalid token.");


            //user.IsEmailVerified = true; // You need this property in your Model!
            //user.VerificationToken = null; // Clear it so it can't be used again
            //await _context.SaveChangesAsync();
            bool emailVerified = await _userService.VerifyEmailAsync(user);
            if (!emailVerified)
                return BadRequest("Failed to verify email.");

            return Ok("Email verified successfully! You can now log in.");
        }

        [HttpPost("login")]
        public async Task<ActionResult> Login([FromBody] UserLoginRequestDTO loginRequest)
        {
            try
            {
                var user = await _userService.Login(loginRequest);
                var token =await _userService.CreateToken(loginRequest); // Token creation belongs here or in a separate TokenService
                return Ok(new { message = "Success", token, userId = user.Id });
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
        }

       

    }
}
