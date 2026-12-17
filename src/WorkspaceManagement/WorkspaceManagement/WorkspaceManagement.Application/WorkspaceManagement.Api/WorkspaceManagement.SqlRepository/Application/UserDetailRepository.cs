using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WorkspaceManagement.IRepository.Application;
using WorkspaceManagement.Models.Entities.Application;

namespace WorkspaceManagement.SqlRepository.Application
{
    public class UserDetailRepository : BaseRepository<UserDetailEntity>, IUserDetailRepository
    {
        public UserDetailRepository(WorkspaceDbContext context) : base(context) { }

        public async Task<bool> DeleteUserDetail(Guid userId)
        {
            var dbContext = _context;
            {
                 var userDetails=  dbContext.UserDetails.Where(item =>item.UserId==userId);
                foreach (var item in userDetails)
                {
                    item.Deleted = true;
                }
                dbContext.UserDetails.UpdateRange(userDetails);
                await dbContext.SaveChangesAsync();
                return true;
            }
        }

        public  async Task<UserDetailEntity> GetUserDetail(Guid userId)
        {
            var dbContext = _context;
            {
                var userDetails = await dbContext.UserDetails.FirstOrDefaultAsync(item => item.UserId == userId && item.Deleted==false);
                return userDetails;
            }
        }
    }
}