using DataLayer.Entities;
using DataLayer.Repositories.Abstraction;
using DataLayer.Repositories.GenericType;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataLayer.Repositories
{
    public class UserRepository : GenericRepository<User>, IUserRepository
    {
        public UserRepository(TpeduContext ctx) : base(ctx) { }

        public async Task<User?> FindByEmailAsync(string email)
            => await _dbSet.Include(u => u.Role)
                           .FirstOrDefaultAsync(u => u.Email == email);

        public async Task<bool> ExistsByEmailAsync(string email)
            => await _dbSet.AnyAsync(u => u.Email == email);

        public async Task<User?> FindWithRoleByIdAsync(string userId)
            => await _dbSet.Include(u => u.Role).FirstOrDefaultAsync(u => u.Id == userId);
    }
}
