using DataLayer.Entities;
using DataLayer.Repositories.GenericType.Abstraction;

namespace DataLayer.Repositories.Abstraction;

public interface IClassRepository : IGenericRepository<Class>
{
    Task<List<Class>> GetClassesByTutorAsync(string tutorId);
    Task<List<Class>> GetAvailableClassesAsync();
}
