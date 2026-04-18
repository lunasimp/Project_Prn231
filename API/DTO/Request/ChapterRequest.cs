using System.ComponentModel.DataAnnotations;

namespace API.DTO.Request
{
    public class EditChapterRequest
    {
        [Required(ErrorMessage = "ChapterId is required")]
        [Range(1, int.MaxValue, ErrorMessage = "ChapterId must be greater than 0")]
        public int ChapterId { get; set; }
        
        [Range(1, int.MaxValue, ErrorMessage = "NumberChapter must be greater than 0")]
        public int? NumberChapter { get; set; }
        
        [StringLength(100, MinimumLength = 1, ErrorMessage = "ChapterName must be between 1 and 100 characters")]
        public string? ChapterName { get; set; }
        
        [MaxLength(50000, ErrorMessage = "Contents1 cannot exceed 50000 characters")]
        public string? Contents1 { get; set; }
        
        [MaxLength(50000, ErrorMessage = "Contents2 cannot exceed 50000 characters")]
        public string? Contents2 { get; set; }
    }
    
    public class AddChapterRequest
    {
        [Required(ErrorMessage = "BookId is required")]
        [Range(1, int.MaxValue, ErrorMessage = "BookId must be greater than 0")]
        public int bookId { get; set; }
        
        [Range(1, int.MaxValue, ErrorMessage = "NumberChapter must be greater than 0")]
        public int? NumberChapter { get; set; }
        
        [Required(ErrorMessage = "ChapterName is required")]
        [StringLength(100, MinimumLength = 1, ErrorMessage = "ChapterName must be between 1 and 100 characters")]
        public string? ChapterName { get; set; }
        
        [MaxLength(50000, ErrorMessage = "Contents1 cannot exceed 50000 characters")]
        public string? Contents1 { get; set; }
        
        [MaxLength(50000, ErrorMessage = "Contents2 cannot exceed 50000 characters")]
        public string? Contents2 { get; set; }
    }
}
