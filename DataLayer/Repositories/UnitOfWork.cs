using DataLayer.Entities;
using DataLayer.Repositories.Abstraction;
using DataLayer.Repositories.GenericType.Abstraction;
using Microsoft.EntityFrameworkCore.Storage;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;

namespace DataLayer.Repositories
{
    public class UnitOfWork : IUnitOfWork, IDisposable
    {
        private readonly TpeduContext _ctx;

        public IUserRepository Users { get; }
        public IRoleRepository Roles { get; }
        public IGenericRepository<StudentProfile> StudentProfiles { get; }
        public IGenericRepository<ParentProfile> ParentProfiles { get; }
        public IGenericRepository<TutorProfile> TutorProfiles { get; }
        public IGenericRepository<Media> Media { get; }

        public UnitOfWork(TpeduContext ctx,
            IUserRepository users,
            IRoleRepository roles,
            IGenericRepository<StudentProfile> studentProfiles,
            IGenericRepository<ParentProfile> parentProfiles,
            IGenericRepository<TutorProfile> tutorProfiles,
            IGenericRepository<Media> media)
        {
            _ctx = ctx;
            Users = users;
            Roles = roles;
            StudentProfiles = studentProfiles;
            ParentProfiles = parentProfiles;
            TutorProfiles = tutorProfiles;
            Media = media;
        }

        public Task<int> SaveChangesAsync() => _ctx.SaveChangesAsync();

        public async Task<IDbContextTransaction> BeginTransactionAsync()
            => await _ctx.Database.BeginTransactionAsync();

        public void Dispose() => _ctx.Dispose();
    }

}
