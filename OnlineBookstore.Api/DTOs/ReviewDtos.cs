namespace OnlineBookstore.Api.DTOs
{
    public class AddReviewDto
    {
        public int Rating { get; set; }
        public string CommentText { get; set; } = string.Empty;
    }

    public class ReviewResultDto
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string Username { get; set; } = string.Empty;
        public int BookId { get; set; }
        public int Rating { get; set; }
        public string CommentText { get; set; } = string.Empty;
    }
}
