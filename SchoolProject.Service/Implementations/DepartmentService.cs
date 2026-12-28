using Microsoft.EntityFrameworkCore;
using SchoolProject.Domain.Entities;
using SchoolProject.Domain.Helpers;
using SchoolProject.Infrastructure.Abstracts;
using SchoolProject.Service.Abstracts;

namespace SchoolProject.Service.Implementations
{
    public class DepartmentService : IDepartmentService
    {
        #region Fields
        private readonly IDepartmentRepository _departmentRepository;
        #endregion

        #region Constructors
        public DepartmentService(IDepartmentRepository departmentRepository)
        {
            _departmentRepository = departmentRepository;
        }

        #endregion

        #region Handle Functions
        public async Task<Department> GetDepartmentById(int id)
        {
            var department = await _departmentRepository.GetByIdAsync(id);
            return department;
        }

        public async Task<Department> GetDepartmentByIdWithInclude(int id)
        {
            var department = await _departmentRepository.GetTableNoTracking().Where(x => x.DID.Equals(id))
                                                       .Include(x => x.DepartmentSubjects).ThenInclude(x => x.Subject)
                                                       .Include(x => x.Instructors)
                                                       .Include(x => x.Instructor)
                                                       .FirstOrDefaultAsync();
            return department;
        }

        public async Task<List<Department>> GetDepartmentListAsync()
        {
            return await _departmentRepository.GetDepartmentListAsync();
        }


        public IQueryable<Department> FilterDepartmentPaginatedQuerable(DepartmentOrderingEnum orderingEnum, string search)
        {
            var querable = _departmentRepository.GetTableNoTracking().AsQueryable();
            if (search != null)
            {
                querable = querable.Where(x => x.DNameEn.Contains(search));
            }
            switch (orderingEnum)
            {
                case DepartmentOrderingEnum.DeptID:
                    querable = querable.OrderBy(x => x.DID);
                    break;
                case DepartmentOrderingEnum.Name:
                    querable = querable.OrderBy(x => x.DNameEn);
                    break;
                default:
                    querable = querable.OrderBy(x => x.DID);
                    break;
            }
            return querable;
        }

        public async Task<bool> IsNameArExist(string nameAr)
        {
            var department = await _departmentRepository
                .GetTableNoTracking()
                .AnyAsync(x => x.DNameAr == nameAr);

            if (!department) return false;
            return true;
        }

        public async Task<bool> IsNameEnExist(string nameEn)
        {
            var department = await _departmentRepository
                .GetTableNoTracking()
                .AnyAsync(x => x.DNameEn == nameEn);

            if (!department) return false;
            return true;
        }

        public async Task<string> AddAsync(Department department)
        {
            await _departmentRepository.AddAsync(department);

            return "Success";
        }

        public async Task<string> EditAsync(Department department)
        {
            await _departmentRepository.UpdateAsync(department);
            return "Success";
        }

        public async Task<bool> IsNameArExistExcludeSelf(string nameAr, int id)
        {
            var department = await _departmentRepository
                 .GetTableNoTracking()
                 .AnyAsync(x => x.DNameAr == nameAr & !x.DID.Equals(id));

            if (!department) return false;
            return true;
        }

        public async Task<bool> IsNameEnExistExcludeSelf(string nameEn, int id)
        {
            var department = await _departmentRepository
            .GetTableNoTracking()
                 .AnyAsync(x => x.DNameEn == nameEn & !x.DID.Equals(id));

            if (!department) return false;
            return true;
        }

        public async Task<DeleteDepartmentEnum> DeleteAsync(Department department)
        {
            var hasStudents =
                await _departmentRepository.HasStudentsAsync(department.DID);

            var hasInstructors =
                await _departmentRepository.HasInstructorsAsync(department.DID);
            var hasSubjects =
                await _departmentRepository.HasDepartmentSubjectsAsync(department.DID);

            if (hasStudents || hasInstructors || hasSubjects)
                return DeleteDepartmentEnum.HasRelatedData;

            await _departmentRepository.DeleteAsync(department);

            return DeleteDepartmentEnum.Success;
        }

        public async Task<bool> IsDepartmentIdExist(int DepartmentId)
        {
            return await _departmentRepository.GetTableNoTracking().AnyAsync(x => x.DID.Equals(DepartmentId));
        }


        #endregion

    }
}
