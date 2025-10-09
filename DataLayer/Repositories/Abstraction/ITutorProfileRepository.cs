using DataLayer.Entities;
using DataLayer.Repositories.GenericType.Abstraction;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataLayer.Repositories.Abstraction
{
    public interface ITutorProfileRepository : IGenericRepository<TutorProfile>
    {
        Task<TutorProfile?> GetByUserIdAsync(string userId);
        Task<IReadOnlyList<(User user, TutorProfile profile)>> GetPendingTutorsAsync();
    }
}
