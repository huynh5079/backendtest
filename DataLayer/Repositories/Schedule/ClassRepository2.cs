using DataLayer.Entities;
using DataLayer.Repositories.Abstraction.Schedule;
using DataLayer.Repositories.GenericType;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataLayer.Repositories.Schedule
{
    public class ClassRepository2 : GenericRepository<Class>, IClassRepository2
    {
        public ClassRepository2(TpeduContext context) : base(context) { }

        // hide CreateAsync base
        public new async Task CreateAsync(Class entity)
        {
            await _dbSet.AddAsync(entity);
            // uncall SaveChangesAsync()
        }

        // hide UpdateAsync base
        public new Task UpdateAsync(Class entity)
        {
            _dbSet.Attach(entity);
            _context.Entry(entity).State = EntityState.Modified;
            return Task.CompletedTask;
            // uncall SaveChangesAsync()
        }
    }
}
