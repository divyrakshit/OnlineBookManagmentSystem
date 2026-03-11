using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using Microsoft.Data.SqlClient;
using OnlineBookstore.Api.DTOs;
using OnlineBookstore.Api.Services;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace OnlineBookstore.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly DatabaseService _dbService;
        private readonly IConfiguration _configuration;

        public AuthController(DatabaseService dbService, IConfiguration configuration)
        {
            _dbService = dbService;
            _configuration = configuration;
        }

        [HttpPost("register")]
        public IActionResult Register([FromBody] UserRegisterDto request)
        {
            try
            {
                using var connection = _dbService.GetConnection();
                connection.Open();

                // Check if user exists
                var checkQuery = "SELECT COUNT(1) FROM Users WHERE Email = @Email";
                using var checkCmd = new SqlCommand(checkQuery, connection);
                checkCmd.Parameters.AddWithValue("@Email", request.Email);
                var count = Convert.ToInt32(checkCmd.ExecuteScalar());

                if (count > 0)
                    return BadRequest(new { Message = "Email already exists." });

                // Hash password
                var hash = BCrypt.Net.BCrypt.HashPassword(request.Password);

                // Insert user
                var role = string.IsNullOrEmpty(request.Role) ? "User" : request.Role;
                var insertQuery = "INSERT INTO Users (Username, Email, PasswordHash, Role) VALUES (@Username, @Email, @Hash, @Role)";
                using var insertCmd = new SqlCommand(insertQuery, connection);
                insertCmd.Parameters.AddWithValue("@Username", request.Username);
                insertCmd.Parameters.AddWithValue("@Email", request.Email);
                insertCmd.Parameters.AddWithValue("@Hash", hash);
                insertCmd.Parameters.AddWithValue("@Role", role);
                insertCmd.ExecuteNonQuery();

                return Ok(new { Message = "Registration successful." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = ex.Message });
            }
        }

        [HttpPost("login")]
        public IActionResult Login([FromBody] UserLoginDto request)
        {
            try
            {
                using var connection = _dbService.GetConnection();
                connection.Open();

                var query = "SELECT Id, Username, PasswordHash, Role FROM Users WHERE Email = @Input OR Username = @Input";
                using var cmd = new SqlCommand(query, connection);
                cmd.Parameters.AddWithValue("@Input", request.Email);

                using var reader = cmd.ExecuteReader();
                if (!reader.Read())
                    return Unauthorized(new { Message = "Invalid email or password." });

                var userId = Convert.ToInt32(reader["Id"]);
                var username = Convert.ToString(reader["Username"]);
                var hash = Convert.ToString(reader["PasswordHash"]);
                var role = Convert.ToString(reader["Role"]);

                if (!BCrypt.Net.BCrypt.Verify(request.Password, hash))
                    return Unauthorized(new { Message = "Invalid email or password." });

                var token = GenerateJwtToken(userId, username, role);
                return Ok(new { Token = token, Username = username, Role = role });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = ex.Message });
            }
        }

        private string GenerateJwtToken(int userId, string username, string role)
        {
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]!));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
                new Claim(JwtRegisteredClaimNames.Sub, userId.ToString()),
                new Claim(ClaimTypes.NameIdentifier, userId.ToString()),
                new Claim(ClaimTypes.Name, username),
                new Claim(ClaimTypes.Role, role),
            };

            var token = new JwtSecurityToken(
                issuer: _configuration["Jwt:Issuer"],
                audience: _configuration["Jwt:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddDays(1),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}

