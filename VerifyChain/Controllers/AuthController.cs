
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using VerifyChain.Data;
using VerifyChain.DTOs;
using VerifyChain.Helper;
using VerifyChain.Models.Auth;

namespace VerifyChain.Controllers
{
    [ApiController]
    [Route("[controller]/[action]")]
    public class AuthController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IConfiguration _config;
        private readonly IPasswordHasher<User> _hasher;

        public AuthController(AppDbContext db, IConfiguration config, IPasswordHasher<User> hasher)
        {
            _context = db;
            _config = config;
            _hasher = hasher;
        }


        [HttpGet]
        public async Task<IActionResult> ListUsers()
        {
            try
            {
                var dataList = await _context.Users
                    .Select(u => new
                    {
                        u.Id,
                        u.Email,
                        u.CreatedAt,
                        u.RoleID,
                        RoleName = u.Role.Name
                    })
                    .ToListAsync();

                return Ok(new { success = true, data = dataList });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = "Failed to fetch users.", error = ex.Message });
            }
        }
        [HttpGet]
        public async Task<IActionResult> ListStudents()
        {
            try
            {
                var dataList = await _context.Users
                    .Where(x => x.RoleID==3)
                    .Select(u => new
                    {
                        u.Id,
                        u.Name,
                        u.Email,
                    })
                    .ToListAsync();

                return Ok(new { success = true, data = dataList });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = "Failed to fetch users.", error = ex.Message });
            }
        }

        [HttpDelete]
        public async Task<IActionResult> DeleteUser(int UserID)
        {
            if(UserID== null)
            {
                return BadRequest(new { success = false, message = "UserID is required" });
            }
            try
            {
                var userInstance = _context.Users.First(x => x.Id == UserID);
                _context.Users.Remove(userInstance);
                return Ok(new { success = true, message = "User Deleted Successfully." });
            }catch(Exception e)
            {
                return StatusCode(500, new { success = false, message = $"Exception Occured : {e.Message}" });
            }
        }


        [HttpPost]
        public async Task<IActionResult> Register([FromBody] RegisterDTO payload)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(new {success = false, message = "Invalid data"});
            }

            if (await _context.Users.AnyAsync(u => u.Email == payload.Email))
            {
                return BadRequest(new {success = false, message = "Email is already registered"});
            }

            try
            {
                var roleInstance = _context.Roles.FirstOrDefault(x=> x.Id == payload.RoleID);
                if (roleInstance == null)
                {
                    return BadRequest(new {success = false, message = "Role doesnot exists"});
                }
                User user = new User
                {
                    Email = payload.Email,
                    CreatedAt = DateTime.Now,
                    IsActive = true,
                    Role = roleInstance,
                    Name = payload.Name,
                    
                };
                user.PasswordHash = _hasher.HashPassword(user, payload.Password);
                await _context.Users.AddAsync(user);
                await _context.SaveChangesAsync();
                return Ok(new {success = true, message = "User Registered Successfully"});
            }
            catch (DbUpdateException ex)
            {
                var innerMessage = ex.InnerException?.Message;
                return BadRequest(new 
                { 
                    success = false, 
                    message = "An error occurred while saving the entity changes.",
                    error = innerMessage
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new {success = false, message = ex.Message});
            }
        }


        [HttpPost]
        public async Task<IActionResult> Login([FromBody] LoginDTO payload)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(new 
                    { 
                        success = false, 
                        message = "Invalid data", 
                        errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage) 
                    });
                }

                var user = _context.Users.SingleOrDefault(u => u.Email == payload.Email);
                if (user == null)
                {
                    return NotFound(new 
                    { 
                        success = false, 
                        message = "User does not exist, please register." 
                    });
                }

                var result = _hasher.VerifyHashedPassword(user, user.PasswordHash, payload.Password);
                if (result == PasswordVerificationResult.Failed)
                {
                    return Unauthorized(new 
                    { 
                        success = false, 
                        message = "Invalid password" 
                    });
                }

                var tokenHelper = new TokenHelper(_config, _context);
                var accessToken = tokenHelper.GenerateJwtToken(user); 
                var refreshToken = await tokenHelper.GenerateAndStoreRefreshTokenAsync(user);

                var response = new
                {
                    success = true,
                    email = user.Email,
                    userId = user.Id,
                    tokens = new
                    {
                        access = accessToken,
                        refresh = refreshToken
                    },
                    message = "Login successful"
                };

                return Ok(response);
            }
            catch (FormatException ex)
            {
                // Catch specific formatting issues (like your Base64 hash error)
                return StatusCode(500, new 
                { 
                    success = false, 
                    message = "Password format is invalid or corrupted.", 
                    error = ex.Message 
                });
            }
            catch (Exception ex)
            {
                // General catch-all for unexpected errors
                return StatusCode(500, new 
                { 
                    success = false, 
                    message = "An unexpected error occurred during login.", 
                    error = ex.Message 
                });
            }
        }


        [HttpPost]
        public async Task<IActionResult> RefreshToken([FromBody] RefreshTokenDTO dto)
        {
            var _tokenHelper = new TokenHelper(_config,_context);
            var storedToken = await _context.RefreshTokens
                .Include(rt => rt.User)
                .FirstOrDefaultAsync(rt => rt.Token == dto.RefreshToken && !rt.IsRevoked);

            if (storedToken == null || storedToken.ExpiryDate < DateTime.UtcNow)
            {
                return Unauthorized(new { message = "Invalid or expired refresh token." });
            }

            // Generate new tokens
            var newAccessToken = _tokenHelper.GenerateJwtToken(storedToken.User);

            return Ok(new
            {
                accessToken = newAccessToken,
            });
        }

        [HttpPost]
        public async Task<IActionResult> Logout([FromBody] LogoutDTO dto)
        {
            var token = await _context.RefreshTokens.FirstOrDefaultAsync(r => r.Token == dto.RefreshToken);

            if (token == null)
                return NotFound(new { message = "Refresh token not found." });

            _context.RefreshTokens.Remove(token);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Logged out successfully." });
        }

        

    }
}
