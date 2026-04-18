using System.ComponentModel.DataAnnotations;

namespace API.DTO.Request
{
    public class UpdateBookRequest
    {
        [Required(ErrorMessage = "BookId is required")]
        [Range(1, int.MaxValue, ErrorMessage = "BookId must be greater than 0")]
        public int BookId { get; set; }
        
        public int? UserId { get; set; }
        
        [Required(ErrorMessage = "Title is required")]
        [StringLength(100, MinimumLength = 3, ErrorMessage = "Title must be between 3 and 100 characters")]
        public string Title { get; set; }
        
        [Url(ErrorMessage = "Img must be a valid URL")]
        public string Img { get; set; }
        
        [StringLength(50, ErrorMessage = "AuthorName cannot exceed 50 characters")]
        public string AuthorName { get; set; }
        
        [StringLength(2000, ErrorMessage = "Detail cannot exceed 2000 characters")]
        public string Detail { get; set; }
        
        public List<int> CategoryIds { get; set; } = new List<int>();
    }
    
    public class CreateBoookRequest
    {
        public int? UserId { get; set; }
        
        [Required(ErrorMessage = "Title is required")]
        [StringLength(100, MinimumLength = 3, ErrorMessage = "Title must be between 3 and 100 characters")]
        public string Title { get; set; }
        
        [Url(ErrorMessage = "Img must be a valid URL")]
        public string Img { get; set; }
        
        [StringLength(50, ErrorMessage = "AuthorName cannot exceed 50 characters")]
        public string AuthorName { get; set; }
        
        [StringLength(2000, ErrorMessage = "Detail cannot exceed 2000 characters")]
        public string Detail { get; set; }
        
        public List<int> CategoryIds { get; set; } = new List<int>();
    }
}
