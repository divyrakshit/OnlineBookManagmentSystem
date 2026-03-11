using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using OnlineBookstore.Api.Services;

namespace OnlineBookstore.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class UsersController : ControllerBase
    {
        private readonly DatabaseService _dbService;

        public UsersController(DatabaseService dbService)
        {
            _dbService = dbService;
        }

        [HttpGet]
        public IActionResult GetUsers()
        {
            var users = new List<object>();
            using var connection = _dbService.GetConnection();
            connection.Open();

            var query = "SELECT Id, Username, Email, Role, CreatedAt FROM Users ORDER BY Id DESC";
            using var cmd = new SqlCommand(query, connection);
            using var reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                users.Add(new
                {
                    Id = Convert.ToInt32(reader["Id"]),
                    Username = Convert.ToString(reader["Username"]),
                    Email = Convert.ToString(reader["Email"]),
                    Role = Convert.ToString(reader["Role"]),
                    CreatedAt = Convert.ToDateTime(reader["CreatedAt"])
                });
            }

            return Ok(users);
        }

        [HttpPut("{id}/role")]
        public IActionResult UpdateUserRole(int id, [FromBody] UpdateRoleRequest request)
        {
            if (string.IsNullOrEmpty(request.Role))
                return BadRequest("Role is required.");

            using var connection = _dbService.GetConnection();
            connection.Open();

            var query = "UPDATE Users SET Role = @Role WHERE Id = @Id";
            using var cmd = new SqlCommand(query, connection);
            cmd.Parameters.AddWithValue("@Role", request.Role);
            cmd.Parameters.AddWithValue("@Id", id);

            var rows = cmd.ExecuteNonQuery();
            if (rows == 0) return NotFound("User not found.");

            return NoContent();
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteUser(int id)
        {
            using var connection = _dbService.GetConnection();
            connection.Open();

            var query = "DELETE FROM Users WHERE Id = @Id";
            using var cmd = new SqlCommand(query, connection);
            cmd.Parameters.AddWithValue("@Id", id);

            var rows = cmd.ExecuteNonQuery();
            if (rows == 0) return NotFound("User not found.");

            return NoContent();
        }
    }

    public class UpdateRoleRequest
    {
        public string Role { get; set; } = string.Empty;
    }
}
