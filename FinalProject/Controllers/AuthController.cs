using FinalProject.BLL.Interfaces;
using FinalProject.Models.DTO;
using Microsoft.AspNetCore.Mvc;

namespace FinalProject.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;
        private readonly ILogger<AuthController> _logger;

        public AuthController(IAuthService authService,ILogger<AuthController> logger)
        {
            _authService = authService;
            _logger = logger;
        }

        [HttpPost("login")]
        public async Task<ActionResult<string>> Login(LoginDTO login)
        {
            try
            {
                var token = await _authService.Login(login);
                _logger.LogInformation($"user {login.UserName} logged in");
                return Ok(new { token = token });

            }
            catch (UnauthorizedAccessException ex) { 
                return Unauthorized();
            }
        }
        [HttpPost("register")]
        public async Task<ActionResult> Register(RegisterDTO register)
        {
            try
            {
                await _authService.Register(register);
                _logger.LogInformation($"user {register.UserName} registered ssuccessfully");
                return Ok();
            }
            catch (Exception ex)
            {
                _logger.LogError($"user {register.UserName}  can't register\n {ex}");
                return BadRequest();
            }
        }
    }
}
