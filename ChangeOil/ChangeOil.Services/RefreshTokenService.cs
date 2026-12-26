using ChangeOil.Model.Exceptions;
using ChangeOil.Services.Database;
using ChangeOil.Services.Resources;
using Microsoft.EntityFrameworkCore;

namespace ChangeOil.Services
{
    public class RefreshTokenService : IRefreshTokenService
    {
        private readonly ChangeOilDbContext _context;

        public RefreshTokenService(ChangeOilDbContext context)
        {
            _context = context;
        }

        public async Task<RefreshToken> GetStoredTokenAsync(string refreshToken)
        {
            var token = await _context.RefreshTokens.FirstOrDefaultAsync(rt => rt.Token == refreshToken);

            if (token == null)
            {
                throw new ClientException(Messages.SessionNotFound);
            }

            return token;
        }

        public async Task InsertAsync(RefreshToken refreshToken)
        {
            await _context.RefreshTokens.AddAsync(refreshToken);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAllUserRefreshTokensAsync(int userId)
        {
            _context.RefreshTokens.RemoveRange(_context.RefreshTokens.Where(rt => rt.UserId == userId));
            await _context.SaveChangesAsync();
        }
    }
}
