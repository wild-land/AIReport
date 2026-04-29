using Microsoft.AspNetCore.Mvc;
using AIStatement.Api.Services;

namespace AIStatement.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IUserService _userService;

        public AuthController(IUserService userService)
        {
            _userService = userService;
        }

        /// <summary>
        /// 用户注册
        /// </summary>
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] AuthRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Username) || string.IsNullOrWhiteSpace(request.Password))
            {
                return BadRequest(new { error = "用户名和密码不能为空" });
            }

            if (request.Username.Length < 3 || request.Username.Length > 20)
            {
                return BadRequest(new { error = "用户名长度应在 3-20 个字符之间" });
            }

            if (request.Password.Length < 6)
            {
                return BadRequest(new { error = "密码长度至少为 6 个字符" });
            }

            var user = await _userService.RegisterAsync(request.Username, request.Password);

            if (user == null)
            {
                return Conflict(new { error = "用户名已存在" });
            }

            return Ok(new AuthResponse
            {
                Token = user.Token!,
                Username = user.Username,
                UserId = user.Id
            });
        }

        /// <summary>
        /// 用户登录
        /// </summary>
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] AuthRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Username) || string.IsNullOrWhiteSpace(request.Password))
            {
                return BadRequest(new { error = "用户名和密码不能为空" });
            }

            var user = await _userService.LoginAsync(request.Username, request.Password);

            if (user == null)
            {
                return Unauthorized(new { error = "用户名或密码错误" });
            }

            return Ok(new AuthResponse
            {
                Token = user.Token!,
                Username = user.Username,
                UserId = user.Id
            });
        }

        /// <summary>
        /// 获取当前登录用户信息
        /// </summary>
        [HttpGet("me")]
        public async Task<IActionResult> GetCurrentUser()
        {
            var token = Request.Headers["Authorization"].FirstOrDefault()?.Replace("Bearer ", "");

            if (string.IsNullOrEmpty(token))
            {
                return Unauthorized(new { error = "未登录" });
            }

            var user = await _userService.GetUserByTokenAsync(token);

            if (user == null)
            {
                return Unauthorized(new { error = "Token 无效或已过期" });
            }

            return Ok(new AuthResponse
            {
                Token = user.Token!,
                Username = user.Username,
                UserId = user.Id
            });
        }
    }

    public class AuthRequest
    {
        public string Username { get; set; } = null!;
        public string Password { get; set; } = null!;
    }

    public class AuthResponse
    {
        public string Token { get; set; } = null!;
        public string Username { get; set; } = null!;
        public long UserId { get; set; }
    }
}
