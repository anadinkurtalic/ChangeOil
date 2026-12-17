using ChangeOil.Model.Access;
using ChangeOil.Model.Messages;
using ChangeOil.Model.Requests;
using ChangeOil.Services;
using ChangeOil.WebAPI.Services.AccessManager;
using ChangeOil.WebAPI.Services.Messaging;
using Microsoft.AspNetCore.Mvc;

namespace ChangeOil.WebAPI.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class AccessController : ControllerBase
    {
        private readonly IAccessManager _accessManager;
        private readonly IUserService _userService;
        private readonly IMessagePublisher _messagePublisher;
        private readonly ILogger<AccessController> _logger;

        public AccessController(
            IAccessManager accessManager,
            IUserService userService,
            IMessagePublisher messagePublisher,
            ILogger<AccessController> logger)
        {
            _accessManager = accessManager;
            _userService = userService;
            _messagePublisher = messagePublisher;
            _logger = logger;
        }

        [HttpPost("Login")]
        public async Task<ActionResult<UserLoginResponse>> Login([FromBody] UserLoginRequest request)
        {
            return Ok(await _accessManager.LoginAsync(request));
        }

        [HttpPost("LoginWithRefreshToken")]
        public async Task<ActionResult<UserLoginResponse>> LoginWithRefreshToken([FromBody] RefreshAccessTokenRequest request)
        {
            return Ok(await _accessManager.LoginWithRefreshTokenAsync(request));
        }

        /// <summary>
        /// Registers a new client. After registration a message is published to RabbitMQ and the Worker sends a welcome email.
        /// </summary>
        [HttpPost("Register")]
        public async Task<IActionResult> Register([FromBody] UserInsertRequest request)
        {
            var user = await _userService.InsertAsync(request);

            try
            {
                await _messagePublisher.PublishEmailAsync(new EmailMessage
                {
                    To = user.Email,
                    Subject = "Welcome to ChangeOil",
                    Body = $"Dear {user.FirstName}, your account has been created successfully. " +
                           "You can now book appointments at workshops and follow the repair status of your vehicle."
                });
            }
            catch (Exception ex)
            {
                // The registration succeeded; a failed notification must not roll it back.
                _logger.LogWarning(ex, "The welcome message for user {Username} was not published to RabbitMQ.", user.Username);
            }

            return Ok(new { message = "Registration was successful. You can now sign in." });
        }
    }
}
