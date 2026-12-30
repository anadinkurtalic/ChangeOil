using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using ChangeOil.Common.Services.Configuration;
using ChangeOil.Common.Services.CryptoService;
using ChangeOil.Model.Access;
using ChangeOil.Model.Exceptions;
using ChangeOil.Model.Responses;
using ChangeOil.Services;
using ChangeOil.Services.Resources;
using ChangeOil.Services.Database;
using Microsoft.IdentityModel.Tokens;

namespace ChangeOil.WebAPI.Services.AccessManager
{
    public class AccessManager : IAccessManager
    {
        private const int RefreshTokenLifetimeInDays = 7;

        private readonly IUserService _userService;
        private readonly IConfiguration _configuration;
        private readonly ICryptoService _cryptoService;
        private readonly IRefreshTokenService _refreshTokenService;

        public AccessManager(IUserService userService, IConfiguration configuration, ICryptoService cryptoService, IRefreshTokenService refreshTokenService)
        {
            _userService = userService;
            _configuration = configuration;
            _cryptoService = cryptoService;
            _refreshTokenService = refreshTokenService;
        }

        public async Task<UserLoginResponse> LoginAsync(UserLoginRequest request)
        {
            var user = await _userService.GetByUsernameAsync(request.Username);

            // The same message for an unknown username and a wrong password, so existing users are not revealed.
            if (user == null || !_cryptoService.Verify(user.PasswordHash, user.PasswordSalt, request.Password))
            {
                throw new ClientException(Messages.WrongCredentials);
            }

            if (!user.IsActive)
            {
                throw new ClientException(Messages.AccountDeactivated);
            }

            if (user.WorkshopIsActive == false)
            {
                throw new ClientException(Messages.WorkshopDeactivated);
            }

            return await CreateTokensAsync(user);
        }

        public async Task<UserLoginResponse> LoginWithRefreshTokenAsync(RefreshAccessTokenRequest request)
        {
            if (string.IsNullOrEmpty(request.RefreshToken))
            {
                throw new ClientException(Messages.RefreshTokenRequired);
            }

            var refreshToken = await _refreshTokenService.GetStoredTokenAsync(request.RefreshToken);

            if (refreshToken.ExpiresAt < DateTime.UtcNow)
            {
                throw new ClientException(Messages.SessionExpired);
            }

            var user = await _userService.GetWithRoleByIdAsync(refreshToken.UserId)
                ?? throw new ClientException(Messages.UserNotFound);

            if (!user.IsActive)
            {
                throw new ClientException(Messages.AccountDeactivated);
            }

            if (user.WorkshopIsActive == false)
            {
                throw new ClientException(Messages.WorkshopDeactivated);
            }

            await _refreshTokenService.DeleteAllUserRefreshTokensAsync(user.Id);

            return await CreateTokensAsync(user);
        }

        private async Task<UserLoginResponse> CreateTokensAsync(UserResponse user)
        {
            var refreshTokenValue = GenerateRefreshToken();

            await _refreshTokenService.InsertAsync(new RefreshToken
            {
                UserId = user.Id,
                Token = refreshTokenValue,
                ExpiresAt = DateTime.UtcNow.AddDays(RefreshTokenLifetimeInDays)
            });

            return new UserLoginResponse
            {
                Accesstoken = GenerateToken(user),
                Refreshtoken = refreshTokenValue
            };
        }

        private string GenerateToken(UserResponse user)
        {
            var secretKey = Encoding.UTF8.GetBytes(_configuration.GetRequiredValue("JWT_SECRET_KEY"));
            var durationInMinutes = int.Parse(_configuration.GetRequiredValue("JWT_DURATION_MINUTES"));

            var claims = new List<Claim>
            {
                new Claim(ClaimNames.Id, user.Id.ToString()),
                new Claim(ClaimNames.FirstName, user.FirstName),
                new Claim(ClaimNames.LastName, user.LastName),
                new Claim(ClaimNames.Email, user.Email),
                new Claim(ClaimNames.Role, user.Role),
                new Claim(ClaimNames.IsActive, user.IsActive.ToString())
            };

            // Workshop employees see the name of their workshop in the desktop application, which also needs its id
            // (e.g. for the free appointment slots).
            if (!string.IsNullOrEmpty(user.WorkshopName))
            {
                claims.Add(new Claim(ClaimNames.WorkshopName, user.WorkshopName));
            }
            if (user.WorkshopId.HasValue)
            {
                claims.Add(new Claim(ClaimNames.WorkshopId, user.WorkshopId.Value.ToString()));
            }

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims),
                Expires = DateTime.UtcNow.AddMinutes(durationInMinutes),
                Issuer = _configuration.GetRequiredValue("JWT_ISSUER"),
                Audience = _configuration.GetRequiredValue("JWT_AUDIENCE"),
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(secretKey), SecurityAlgorithms.HmacSha256Signature)
            };

            var tokenHandler = new JwtSecurityTokenHandler();
            return tokenHandler.WriteToken(tokenHandler.CreateToken(tokenDescriptor));
        }

        private static string GenerateRefreshToken()
        {
            return Convert.ToBase64String(RandomNumberGenerator.GetBytes(64));
        }
    }
}
