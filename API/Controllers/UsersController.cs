using API.DTO;
using API.Repositories.IRepositories;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using System.Security.Cryptography;
using System.Text;

namespace API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly IUserRepository _userRepository;
        private readonly IMapper _mapper;

        public UsersController(IUserRepository userRepository, IMapper mapper)
        {
            _userRepository = userRepository;
            _mapper = mapper;
        }

        // GET: api/users
        /*[HttpGet]
        public async Task<IActionResult> GetUsers()
        {
            var userId = HttpContext.Session.GetString("userId");
            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized();
            }

            var user = await _userRepository.GetUserByIdAsync(int.Parse(userId));
            if (user.User == null || user.User.RoleId != 0)
            {
                return Forbid();
            }

            var users = await _userRepository.GetAllUsersAsync();
            return Ok(users);
        }*/

        [HttpGet]
        public async Task<IActionResult> GetUsers()
        {
            var users = await _userRepository.GetAllUsersAsync();

            var userDtos = users.Select(u => new UserDto
            {
                UserId = u.UserId,
                UserName = u.UserName,
                Address = u.Address,
                Phone = u.Phone,
                Email = u.Email,
                Avatar = u.Avatar,
                RoleId = u.RoleId,
                RoleName = u.Role != null ? u.Role.RoleName : "Unknown",
                Active = u.Active
            }).ToList();
            return Ok(userDtos);
        }


        [HttpPut("{id}/deactivate")]
        public async Task<IActionResult> DeactivateUser(int id)
        {
            var user = await _userRepository.GetUserById(id);
            if (user == null)
            {
                return NotFound(new { message = "User not found" });
            }

            user.Active = false;
            await _userRepository.UpdateUserAsync(user);

            return Ok(new { message = "User deactivated successfully" });
        }

        [HttpPut("{id}/updaetroleadmin")]
        public async Task<IActionResult> UpdateRoleAdmin(int id)
        {
            var user = await _userRepository.GetUserById(id);
            if (user == null)
            {
                return NotFound(new { message = "User not found" });
            }

            user.RoleId = 0;
            await _userRepository.UpdateUserAsync(user);

            return Ok(new { message = "User change role to Admin successfully" });
        }

        [HttpPut("{id}/updaetroleuser")]
        public async Task<IActionResult> UpdateRoleUser(int id)
        {
            var user = await _userRepository.GetUserById(id);
            if (user == null)
            {
                return NotFound(new { message = "User not found" });
            }

            user.RoleId = 1;
            await _userRepository.UpdateUserAsync(user);

            return Ok(new { message = "User change role to Admin successfully" });
        }

        [HttpPut("{id}/activate")]
        public async Task<IActionResult> ActivateUser(int id)
        {
            var user = await _userRepository.GetUserById(id);
            if (user == null)
            {
                return NotFound(new { message = "User not found" });
            }

            user.Active = true;
            await _userRepository.UpdateUserAsync(user);

            return Ok(new { message = "User deactivated successfully" });
        }

        // GET: api/users/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> GetUser(int id)
        {
            var (user, readings) = await _userRepository.GetUserByIdAsync(id);
            if (user == null)
            {
                return NotFound();
            }

            return Ok(new { User = user, Readings = readings });
        }
        [HttpGet("/userDetail/{id}")]
        public async Task<IActionResult> GetUserDetail(int id)
        {
            var user = await _userRepository.GetUserById(id);
            if (user == null)
            {
                return NotFound();
            }

            return Ok(user);
        }

        // PUT: api/users/{id}
        [HttpPut]
        [Authorize]
        public async Task<IActionResult> UpdateUser([FromBody] UserUpdateRequest request)
        {
            Console.WriteLine($"[API DEBUG] Received UpdateUser request for UserId: {request.Id}");
            Console.WriteLine($"[API DEBUG] Avatar in request: {request.Avatar ?? "NULL"}");
            
            var user = (await _userRepository.GetUserById(request.Id));
            if (user == null)
            {
                Console.WriteLine($"[API DEBUG] User not found: {request.Id}");
                return NotFound();
            }

            Console.WriteLine($"[API DEBUG] Current Avatar in DB: {user.Avatar ?? "NULL"}");

            user.Email = request.Email;
            user.Address = request.Address;
            user.Phone = request.Phone;
            user.Password = request.Password;
            
            // Luôn cập nhật Avatar (cho phép set NULL để xóa avatar)
            Console.WriteLine($"[API DEBUG] Updating Avatar from '{user.Avatar ?? "NULL"}' to '{request.Avatar ?? "NULL"}'");
            user.Avatar = request.Avatar;
            
            await _userRepository.UpdateUserAsync(user);
            Console.WriteLine($"[API DEBUG] User updated successfully. Avatar is now: {user.Avatar ?? "NULL"}");
            
            return Ok(user);
        }

        // GET: api/users/statistics/book-views
        [HttpGet("statistics/book-views")]
        public async Task<IActionResult> GetBookViewStatistics()
        {
            var (titles, viewCounts) = await _userRepository.GetBookViewStatisticsAsync();
            return Ok(new { Titles = titles, ViewCounts = viewCounts });
        }

        // GET: api/users/statistics/user-book-views
        [HttpGet("statistics/user-book-views")]
        public async Task<IActionResult> GetUserBookViewStatistics()
        {
            var (usernames, viewCounts) = await _userRepository.GetUserBookViewStatisticsAsync();
            return Ok(new { Usernames = usernames, ViewCounts = viewCounts });
        }

        private string HashPassword(string password)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
                StringBuilder builder = new StringBuilder();
                foreach (byte b in bytes)
                {
                    builder.Append(b.ToString("x2"));
                }
                return builder.ToString();
            }
        }
    }

    public class UserUpdateRequest
    {
        [Required(ErrorMessage = "Id is required")]
        [Range(1, int.MaxValue, ErrorMessage = "Id must be greater than 0")]
        public int Id { get; set; }
        
        [StringLength(100, MinimumLength = 6, ErrorMessage = "Password must be between 6 and 100 characters")]
        public string Password { get; set; }
        
        [EmailAddress(ErrorMessage = "Email must be a valid email address")]
        [StringLength(50, ErrorMessage = "Email cannot exceed 50 characters")]
        public string Email { get; set; }
        
        [StringLength(100, ErrorMessage = "Address cannot exceed 100 characters")]
        public string Address { get; set; }
        
        [Phone(ErrorMessage = "Phone must be a valid phone number")]
        [StringLength(20, ErrorMessage = "Phone cannot exceed 20 characters")]
        public string Phone { get; set; }
        
        [StringLength(500, ErrorMessage = "Avatar path cannot exceed 500 characters")]
        public string? Avatar { get; set; }
    }
}
