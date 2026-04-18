using System.ComponentModel.DataAnnotations;

namespace API.DTO
{
    public class UserDto
    {
        public int UserId { get; set; }
        
        [Required(ErrorMessage = "UserName is required")]
        [StringLength(50, MinimumLength = 3, ErrorMessage = "UserName must be between 3 and 50 characters")]
        public string UserName { get; set; } = null!;
        
        [StringLength(100, ErrorMessage = "Address cannot exceed 100 characters")]
        public string? Address { get; set; }
        
        [Phone(ErrorMessage = "Phone must be a valid phone number")]
        [StringLength(20, ErrorMessage = "Phone cannot exceed 20 characters")]
        public string? Phone { get; set; }
        
        [EmailAddress(ErrorMessage = "Email must be a valid email address")]
        [StringLength(50, ErrorMessage = "Email cannot exceed 50 characters")]
        public string? Email { get; set; }
        
        [Url(ErrorMessage = "Avatar must be a valid URL")]
        public string? Avatar { get; set; }
        
        [Range(0, 1, ErrorMessage = "RoleId must be 0 (Admin) or 1 (User)")]
        public int RoleId { get; set; }
        
        public string RoleName { get; set; } = null!;
        
        public bool Active { get; set; }
    }
}
