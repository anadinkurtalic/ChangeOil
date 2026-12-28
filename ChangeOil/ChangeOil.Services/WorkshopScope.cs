using ChangeOil.Services.Database;
using Microsoft.EntityFrameworkCore;

namespace ChangeOil.Services
{
    /// <summary>Data of a workshop is only visible to the employees of that workshop.</summary>
    public static class WorkshopScope
    {
        /// <summary>The workshop of the signed-in employee; empty for clients and the platform administrator.</summary>
        public static Task<int?> GetCurrentWorkshopIdAsync(this ChangeOilDbContext dbContext, IAuthenticatedUserAccessor currentUser)
        {
            var userId = currentUser.GetUserId();
            return dbContext.Users.Where(u => u.Id == userId).Select(u => u.WorkshopId).FirstOrDefaultAsync();
        }
    }
}
