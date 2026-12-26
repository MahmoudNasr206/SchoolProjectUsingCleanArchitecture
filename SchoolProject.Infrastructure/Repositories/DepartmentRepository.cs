using Microsoft.EntityFrameworkCore;
using SchoolProject.Domain.Entities;
using SchoolProject.Infrastructure.Abstracts;
using SchoolProject.Infrastructure.Domain;
using SchoolProject.Infrastructure.InfrastructureBases;

namespace SchoolProject.Infrastructure.Repositories
{
    public class DepartmentRepository : GenericRepositoryAsync<Department>, IDepartmentRepository
    {
        #region Fields
        private readonly DbSet<Department> _department;
        #endregion

        #region Constructors
        public DepartmentRepository(ApplicationDBContext dbContext) : base(dbContext)
        {
            _department = dbContext.Set<Department>();
        }

        #endregion

        #region Handle Functions
        public async Task<List<Department>> GetDepartmentListAsync()
        {
            return await _department.ToListAsync();
        }

        public async Task<bool> HasStudentsAsync(int departmentId)
        {
            return await _dbContext.students
                .AnyAsync(x => x.DID == departmentId);
        }

        public async Task<bool> HasInstructorsAsync(int departmentId)
        {
            return await _dbContext.Set<Instructor>()
                .AnyAsync(x => x.DID == departmentId);
        }

        public async Task<bool> HasDepartmentSubjectsAsync(int departmentId)
        {
            return await _dbContext.Set<DepartmentSubject>()
                .AnyAsync(x => x.DID == departmentId);
        }
        #endregion
    }
}
