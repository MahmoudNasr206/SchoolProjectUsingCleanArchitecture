using SchoolProject.Domain.Entities;
using SchoolProject.Infrastructure.InfrastructureBases;

namespace SchoolProject.Infrastructure.Abstracts
{
    public interface IDepartmentRepository : IGenericRepositoryAsync<Department>
    {
        public Task<List<Department>> GetDepartmentListAsync();
        public Task<bool> HasStudentsAsync(int departmentId);
        public Task<bool> HasInstructorsAsync(int departmentId);
        public Task<bool> HasDepartmentSubjectsAsync(int departmentId);

    }
}
