using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Authorization;
using TourMgmtAPI.Models;
using TourMgmtAPI.Services;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.Security.Claims;

namespace TourMgmtAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AccountController : ControllerBase
    {
        private readonly IAuthService _authService;
        private readonly UserManager<IdentityUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;

        public AccountController(IAuthService authService, UserManager<IdentityUser> userManager, RoleManager<IdentityRole> roleManager)
        {
            _authService = authService;
            _userManager = userManager;
            _roleManager = roleManager;
        }

        [HttpPost]
        [Route("register")]
        public async Task<IActionResult> Register([FromBody] RegisterModel model)
        {
            var result = await _authService.Registration(model, "User");
            if (result.Item1 == 0)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new Response { Status = "Error", Message = result.Item2 });
            }
            return Ok(new Response { Status = "Success", Message = result.Item2 });
        }

        [HttpPost]
        [Route("register-admin")]
        public async Task<IActionResult> RegisterAdmin([FromBody] RegisterModel model)
        {
            var result = await _authService.Registration(model, "Admin");
            if (result.Item1 == 0)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new Response { Status = "Error", Message = result.Item2 });
            }
            return Ok(new Response { Status = "Success", Message = result.Item2 });
        }

        [HttpPost]
        [Route("login")]
        public async Task<IActionResult> Login([FromBody] LoginModel model)
        {
            var result = await _authService.Login(model);
            if (result.Item1 == 0)
            {
                return Unauthorized(new Response { Status = "Error", Message = result.Item2.ToString() });
            }
            return Ok(result.Item2);
        }

        [HttpGet]
        [Route("users")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetUsers()
        {
            var users = _userManager.Users.ToList();
            var userList = new List<object>();

            foreach (var user in users)
            {
                var roles = await _userManager.GetRolesAsync(user);
                userList.Add(new
                {
                    id = user.Id,
                    username = user.UserName,
                    email = user.Email,
                    role = roles.FirstOrDefault() ?? "User"
                });
            }

            return Ok(userList);
        }

        [HttpGet]
        [Route("users/current")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetCurrentUser()
        {
            // Check if user is authenticated
            if (User?.Identity?.IsAuthenticated != true)
            {
                return Unauthorized(new Response { Status = "Error", Message = "User not authenticated" });
            }

            // Get user ID from the specific claim type
            var userId = User.FindFirst("http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier")?.Value;

            if (string.IsNullOrEmpty(userId))
            {
                return BadRequest(new Response { Status = "Error", Message = "User ID claim not found in token" });
            }

            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
            {
                return NotFound(new Response { Status = "Error", Message = "User not found" });
            }

            var roles = await _userManager.GetRolesAsync(user);
            return Ok(new
            {
                id = user.Id,
                username = user.UserName,
                email = user.Email,
                role = roles.FirstOrDefault() ?? "User"
            });
        }

        [HttpPatch]
        [Route("users/{userId}/role")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateUserRole(string userId, [FromBody] UpdateRoleModel model)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
            {
                return NotFound(new Response { Status = "Error", Message = "User not found" });
            }

            // Check if the role exists
            if (!await _roleManager.RoleExistsAsync(model.Role))
            {
                return BadRequest(new Response { Status = "Error", Message = $"Role '{model.Role}' does not exist" });
            }

            // Get current roles
            var currentRoles = await _userManager.GetRolesAsync(user);

            // Remove current roles
            var removeResult = await _userManager.RemoveFromRolesAsync(user, currentRoles);
            if (!removeResult.Succeeded)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    new Response { Status = "Error", Message = "Failed to remove current roles" });
            }

            // Add new role
            var addResult = await _userManager.AddToRoleAsync(user, model.Role);
            if (!addResult.Succeeded)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    new Response { Status = "Error", Message = "Failed to add new role" });
            }

            // Get updated roles
            var updatedRoles = await _userManager.GetRolesAsync(user);

            return Ok(new
            {
                id = user.Id,
                username = user.UserName,
                email = user.Email,
                role = updatedRoles.FirstOrDefault() ?? "User"
            });
        }
        [HttpGet]
        [Route("debug/claims")]
        [Authorize]
        public IActionResult DebugClaims()
        {
            var claims = User.Claims.Select(c => new { Type = c.Type, Value = c.Value }).ToList();
            return Ok(new
            {
                IsAuthenticated = User?.Identity?.IsAuthenticated,
                UserName = User?.Identity?.Name,
                Claims = claims
            });
        }
    }
}