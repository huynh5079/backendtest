using DataLayer.Entities;
using DataLayer.Enum;
using DataLayer.Repositories.Abstraction;
using DataLayer.Repositories.GenericType;
using Microsoft.EntityFrameworkCore;

namespace DataLayer.Repositories;

public class ClassRepository : GenericRepository<Class>, IClassRepository
{
    public ClassRepository(TpeduContext context) : base(context)
    {
    }

    public async Task<List<Class>> GetClassesByTutorAsync(string tutorId)
    {
        return await _context.Classes
            .Include(c => c.Subject)
            .Include(c => c.EducationLevel)
            .Include(c => c.ClassSchedules)
            .Where(c => c.TutorId == tutorId)
            .OrderByDescending(c => c.CreatedAt)
            .ToListAsync();
    }

    public async Task<List<Class>> GetAvailableClassesAsync()
    {
        return await _context.Classes
            .Include(c => c.Subject)
            .Include(c => c.EducationLevel)
            .Include(c => c.ClassSchedules)
            .Where(c => c.Status == ClassStatus.Active && c.CurrentStudentCount < c.StudentLimit)
            .OrderByDescending(c => c.CreatedAt)
            .ToListAsync();
    }
}
