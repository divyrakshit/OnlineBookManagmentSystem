using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using OnlineBookstore.Api.DTOs;
using OnlineBookstore.Api.Models;
using OnlineBookstore.Api.Services;

namespace OnlineBookstore.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BooksController : ControllerBase
    {
        private readonly DatabaseService _dbService;

        public BooksController(DatabaseService dbService)
        {
            _dbService = dbService;
        }

        [HttpGet]
        public IActionResult GetAllBooks()
        {
            var books = new List<Book>();
            try
            {
                using var connection = _dbService.GetConnection();
                connection.Open();
                var query = "SELECT Id, Title, Author, Price, Description, ImageUrl FROM Books";
                using var cmd = new SqlCommand(query, connection);
                using var reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    books.Add(new Book
                    {
                        Id = Convert.ToInt32(reader["Id"]),
                        Title = Convert.ToString(reader["Title"]),
                        Author = Convert.ToString(reader["Author"]),
                        Price = Convert.ToDecimal(reader["Price"]),
                        Description = reader.IsDBNull(reader.GetOrdinal("Description")) ? string.Empty : Convert.ToString(reader["Description"]),
                        ImageUrl = reader.IsDBNull(reader.GetOrdinal("ImageUrl")) ? string.Empty : Convert.ToString(reader["ImageUrl"])
                    });
                }
                return Ok(books);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = ex.Message });
            }
        }

        [HttpGet("{id}")]
        public IActionResult GetBook(int id)
        {
            try
            {
                using var connection = _dbService.GetConnection();
                connection.Open();
                var query = "SELECT Id, Title, Author, Price, Description, ImageUrl FROM Books WHERE Id = @Id";
                using var cmd = new SqlCommand(query, connection);
                cmd.Parameters.AddWithValue("@Id", id);

                using var reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    var book = new Book
                    {
                        Id = Convert.ToInt32(reader["Id"]),
                        Title = Convert.ToString(reader["Title"]),
                        Author = Convert.ToString(reader["Author"]),
                        Price = Convert.ToDecimal(reader["Price"]),
                        Description = reader.IsDBNull(reader.GetOrdinal("Description")) ? string.Empty : Convert.ToString(reader["Description"]),
                        ImageUrl = reader.IsDBNull(reader.GetOrdinal("ImageUrl")) ? string.Empty : Convert.ToString(reader["ImageUrl"])
                    };
                    return Ok(book);
                }
                return NotFound(new { Message = "Book not found." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = ex.Message });
            }
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public IActionResult AddBook([FromBody] BookCreateDto request)
        {
            try
            {
                using var connection = _dbService.GetConnection();
                connection.Open();
                var query = "INSERT INTO Books (Title, Author, Price, Description, ImageUrl) VALUES (@Title, @Author, @Price, @Description, @ImageUrl)";
                using var cmd = new SqlCommand(query, connection);
                cmd.Parameters.AddWithValue("@Title", request.Title);
                cmd.Parameters.AddWithValue("@Author", request.Author);
                cmd.Parameters.AddWithValue("@Price", request.Price);
                cmd.Parameters.AddWithValue("@Description", request.Description);
                cmd.Parameters.AddWithValue("@ImageUrl", request.ImageUrl);

                cmd.ExecuteNonQuery();
                return Ok(new { Message = "Book added successfully." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = ex.Message });
            }
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("{id}")]
        public IActionResult UpdateBook(int id, [FromBody] BookUpdateDto request)
        {
            try
            {
                using var connection = _dbService.GetConnection();
                connection.Open();
                var query = "UPDATE Books SET Title = @Title, Author = @Author, Price = @Price, Description = @Description, ImageUrl = @ImageUrl WHERE Id = @Id";
                using var cmd = new SqlCommand(query, connection);
                cmd.Parameters.AddWithValue("@Title", request.Title);
                cmd.Parameters.AddWithValue("@Author", request.Author);
                cmd.Parameters.AddWithValue("@Price", request.Price);
                cmd.Parameters.AddWithValue("@Description", request.Description);
                cmd.Parameters.AddWithValue("@ImageUrl", request.ImageUrl);
                cmd.Parameters.AddWithValue("@Id", id);

                var rows = cmd.ExecuteNonQuery();
                if (rows == 0) return NotFound(new { Message = "Book not found." });

                return Ok(new { Message = "Book updated successfully." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = ex.Message });
            }
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public IActionResult DeleteBook(int id)
        {
            try
            {
                using var connection = _dbService.GetConnection();
                connection.Open();
                var query = "DELETE FROM Books WHERE Id = @Id";
                using var cmd = new SqlCommand(query, connection);
                cmd.Parameters.AddWithValue("@Id", id);

                var rows = cmd.ExecuteNonQuery();
                if (rows == 0) return NotFound(new { Message = "Book not found." });

                return Ok(new { Message = "Book deleted successfully." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = ex.Message });
            }
        }
    }
}

