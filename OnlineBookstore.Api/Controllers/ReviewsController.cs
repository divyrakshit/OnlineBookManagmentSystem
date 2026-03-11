using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using OnlineBookstore.Api.DTOs;
using OnlineBookstore.Api.Services;
using System.Security.Claims;

namespace OnlineBookstore.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReviewsController : ControllerBase
    {
         private readonly DatabaseService _dbService;

         public ReviewsController(DatabaseService dbService)
         {
             _dbService = dbService;
         }

         private int GetUserId()
         {
             var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
             if (int.TryParse(userIdStr, out var userId))
                 return userId;
             throw new UnauthorizedAccessException("Invalid user token");
         }

         [HttpGet("book/{bookId}")]
         public IActionResult GetReviews(int bookId)
         {
             try
             {
                 var reviews = new List<ReviewResultDto>();
                 using var connection = _dbService.GetConnection();
                 connection.Open();

                 var query = @"
                     SELECT r.Id, r.UserId, u.Username, r.BookId, r.Rating, r.CommentText
                     FROM Reviews r
                     JOIN Users u ON r.UserId = u.Id
                     WHERE r.BookId = @BookId
                     ORDER BY r.CreatedAt DESC";

                 using var cmd = new SqlCommand(query, connection);
                 cmd.Parameters.AddWithValue("@BookId", bookId);

                 using var reader = cmd.ExecuteReader();
                 while(reader.Read())
                 {
                     reviews.Add(new ReviewResultDto
                     {
                         Id = Convert.ToInt32(reader["Id"]),
                         UserId = Convert.ToInt32(reader["UserId"]),
                         Username = Convert.ToString(reader["Username"]),
                         BookId = Convert.ToInt32(reader["BookId"]),
                         Rating = Convert.ToInt32(reader["Rating"]),
                         CommentText = reader.IsDBNull(reader.GetOrdinal("CommentText")) ? string.Empty : Convert.ToString(reader["CommentText"])
                     });
                 }
                 return Ok(reviews);
             }
             catch(Exception ex)
             {
                 return StatusCode(500, new { Message = ex.Message });
             }
         }

         [Authorize]
         [HttpPost("book/{bookId}")]
         public IActionResult AddReview(int bookId, [FromBody] AddReviewDto request)
         {
             try
             {
                 if (request.Rating < 1 || request.Rating > 5)
                     return BadRequest(new { Message = "Rating must be between 1 and 5." });

                 var userId = GetUserId();
                 using var connection = _dbService.GetConnection();
                 connection.Open();

                 // Check if user already reviewed this book
                 var checkQuery = "SELECT COUNT(1) FROM Reviews WHERE UserId = @UserId AND BookId = @BookId";
                 using var checkCmd = new SqlCommand(checkQuery, connection);
                 checkCmd.Parameters.AddWithValue("@UserId", userId);
                 checkCmd.Parameters.AddWithValue("@BookId", bookId);
                 var count = Convert.ToInt32(checkCmd.ExecuteScalar());

                 if (count > 0)
                     return BadRequest(new { Message = "You have already reviewed this book." });

                 var insertQuery = "INSERT INTO Reviews (UserId, BookId, Rating, CommentText) VALUES (@UserId, @BookId, @Rating, @CommentText)";
                 using var insertCmd = new SqlCommand(insertQuery, connection);
                 insertCmd.Parameters.AddWithValue("@UserId", userId);
                 insertCmd.Parameters.AddWithValue("@BookId", bookId);
                 insertCmd.Parameters.AddWithValue("@Rating", request.Rating);
                 insertCmd.Parameters.AddWithValue("@CommentText", request.CommentText);
                 
                 insertCmd.ExecuteNonQuery();
                 return Ok(new { Message = "Review added successfully." });
             }
             catch(Exception ex)
             {
                  return StatusCode(500, new { Message = ex.Message });
             }
         }

         [Authorize(Roles = "Admin")]
         [HttpDelete("{id}")]
         public IActionResult DeleteReview(int id)
         {
             try
             {
                 using var connection = _dbService.GetConnection();
                 connection.Open();

                 var query = "DELETE FROM Reviews WHERE Id = @Id";
                 using var cmd = new SqlCommand(query, connection);
                 cmd.Parameters.AddWithValue("@Id", id);

                 var rows = cmd.ExecuteNonQuery();
                 if (rows == 0) return NotFound(new { Message = "Review not found." });

                 return Ok(new { Message = "Review deleted by Admin." });
             }
             catch(Exception ex)
             {
                 return StatusCode(500, new { Message = ex.Message });
             }
         }
    }
}

