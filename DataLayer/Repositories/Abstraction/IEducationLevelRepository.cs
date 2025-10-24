using DataLayer.Entities;
using DataLayer.Repositories.GenericType.Abstraction;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataLayer.Repositories.Abstraction
{
    public interface IEducationLevelRepository : IGenericRepository<EducationLevel>
    {
        Task<EducationLevel?> GetByIdAsync(string id);
    }
}
