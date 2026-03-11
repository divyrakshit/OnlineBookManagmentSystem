using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using OnlineBookstore.Api.DTOs;
using OnlineBookstore.Api.Services;
using System.Security.Claims;

namespace OnlineBookstore.Api.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class CartController : ControllerBase
    {
        private readonly DatabaseService _dbService;

        public CartController(DatabaseService dbService)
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

        [HttpGet]
        public IActionResult GetCart()
        {
            try
            {
                var userId = GetUserId();
                var cartItems = new List<CartItemResultDto>();

                using var connection = _dbService.GetConnection();
                connection.Open();
                var query = @"
                    SELECT c.Id, c.BookId, b.Title, b.Price, c.Quantity 
                    FROM CartItems c
                    JOIN Books b ON c.BookId = b.Id
                    WHERE c.UserId = @UserId";
                using var cmd = new SqlCommand(query, connection);
                cmd.Parameters.AddWithValue("@UserId", userId);

                using var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    var price = Convert.ToDecimal(reader["Price"]);
                    var quantity = Convert.ToInt32(reader["Quantity"]);
                    cartItems.Add(new CartItemResultDto
                    {
                        Id = Convert.ToInt32(reader["Id"]),
                        BookId = Convert.ToInt32(reader["BookId"]),
                        Title = Convert.ToString(reader["Title"]),
                        Price = price,
                        Quantity = quantity,
                        TotalPrice = price * quantity
                    });
                }
                return Ok(cartItems);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = ex.Message });
            }
        }

        [HttpPost]
        public IActionResult AddToCart([FromBody] AddToCartDto request)
        {
            try
            {
                var userId = GetUserId();
                using var connection = _dbService.GetConnection();
                connection.Open();

                // Check if item already in cart
                var checkQuery = "SELECT Id, Quantity FROM CartItems WHERE UserId = @UserId AND BookId = @BookId";
                using var checkCmd = new SqlCommand(checkQuery, connection);
                checkCmd.Parameters.AddWithValue("@UserId", userId);
                checkCmd.Parameters.AddWithValue("@BookId", request.BookId);

                using var reader = checkCmd.ExecuteReader();
                if (reader.Read())
                {
                    // Update quantity
                    var itemId = Convert.ToInt32(reader["Id"]);
                    var existingQuantity = Convert.ToInt32(reader["Quantity"]);
                    reader.Close();

                    var updateQuery = "UPDATE CartItems SET Quantity = @Qty WHERE Id = @Id";
                    using var updateCmd = new SqlCommand(updateQuery, connection);
                    updateCmd.Parameters.AddWithValue("@Qty", existingQuantity + request.Quantity);
                    updateCmd.Parameters.AddWithValue("@Id", itemId);
                    updateCmd.ExecuteNonQuery();

                    return Ok(new { Message = "Cart updated." });
                }
                reader.Close();

                // Insert new item
                var insertQuery = "INSERT INTO CartItems (UserId, BookId, Quantity) VALUES (@UserId, @BookId, @Quantity)";
                using var insertCmd = new SqlCommand(insertQuery, connection);
                insertCmd.Parameters.AddWithValue("@UserId", userId);
                insertCmd.Parameters.AddWithValue("@BookId", request.BookId);
                insertCmd.Parameters.AddWithValue("@Quantity", request.Quantity);
                insertCmd.ExecuteNonQuery();

                return Ok(new { Message = "Item added to cart." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = ex.Message });
            }
        }

        [HttpPut("{id}")]
        public IActionResult UpdateCartItem(int id, [FromBody] UpdateCartItemDto request)
        {
             try
             {
                 var userId = GetUserId();
                 using var connection = _dbService.GetConnection();
                 connection.Open();

                 var query = "UPDATE CartItems SET Quantity = @Quantity WHERE Id = @Id AND UserId = @UserId";
                 using var cmd = new SqlCommand(query, connection);
                 cmd.Parameters.AddWithValue("@Quantity", request.Quantity);
                 cmd.Parameters.AddWithValue("@Id", id);
                 cmd.Parameters.AddWithValue("@UserId", userId);

                 var rows = cmd.ExecuteNonQuery();
                 if (rows == 0) return NotFound(new { Message = "Cart item not found." });

                 return Ok(new { Message = "Quantity updated." });
             }
             catch (Exception ex)
             {
                 return StatusCode(500, new { Message = ex.Message });
             }
        }

        [HttpDelete("{id}")]
        public IActionResult RemoveFromCart(int id)
        {
            try
            {
                var userId = GetUserId();
                using var connection = _dbService.GetConnection();
                connection.Open();

                var query = "DELETE FROM CartItems WHERE Id = @Id AND UserId = @UserId";
                using var cmd = new SqlCommand(query, connection);
                cmd.Parameters.AddWithValue("@Id", id);
                cmd.Parameters.AddWithValue("@UserId", userId);

                var rows = cmd.ExecuteNonQuery();
                if (rows == 0) return NotFound(new { Message = "Cart item not found." });

                return Ok(new { Message = "Item removed from cart." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = ex.Message });
            }
        }
    }
}

