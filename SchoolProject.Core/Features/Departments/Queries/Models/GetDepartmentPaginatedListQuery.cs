using MediatR;
using SchoolProject.Core.Features.Departments.Queries.Results;
using SchoolProject.Core.Wrappers;
using SchoolProject.Domain.Helpers;

namespace SchoolProject.Core.Features.Departments.Queries.Models
{
    public class GetDepartmentPaginatedListQuery : IRequest<PaginatedResult<GetDepartmentPaginatedListResponse>>
    {
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
        public DepartmentOrderingEnum OrderBy { get; set; }
        public string? Search { get; set; }
    }
}
