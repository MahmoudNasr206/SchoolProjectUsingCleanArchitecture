using SchoolProject.Domain.Entities;
using SchoolProject.Domain.Helpers;

namespace SchoolProject.Service.Abstracts
{
    public interface IDepartmentService
    {
        public Task<Department> GetDepartmentByIdWithInclude(int id);
        public Task<Department> GetDepartmentById(int id);
        public Task<List<Department>> GetDepartmentListAsync();
        public IQueryable<Department> FilterDepartmentPaginatedQuerable(DepartmentOrderingEnum orderingEnum, string search);
        public Task<bool> IsNameArExist(string name);
        public Task<bool> IsNameEnExist(string name);
        public Task<bool> IsDepartmentIdExist(int DepartmentId);
        public Task<string> AddAsync(Department department);
        public Task<string> EditAsync(Department department);
        public Task<bool> IsNameArExistExcludeSelf(string name, int id);
        public Task<bool> IsNameEnExistExcludeSelf(string name, int id);
        public Task<DeleteDepartmentEnum> DeleteAsync(Department department);




    }
}
