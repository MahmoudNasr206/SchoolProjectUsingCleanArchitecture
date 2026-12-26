using AutoMapper;
using MediatR;
using Microsoft.Extensions.Localization;
using SchoolProject.Core.Bases;
using SchoolProject.Core.Features.Departments.Queries.Models;
using SchoolProject.Core.Features.Departments.Queries.Results;
using SchoolProject.Core.Resources;
using SchoolProject.Core.Wrappers;
using SchoolProject.Domain.Entities;
using SchoolProject.Service.Abstracts;
using System.Linq.Expressions;

namespace SchoolProject.Core.Features.Departments.Queries.Handlers
{
    public class DepartmentQueryHandler : ResponseHandler,
                                          IRequestHandler<GetDepartmentByIDQuery, Response<GetDepartmentByIDResponse>>,
                                          IRequestHandler<GetDepartmentListQuery, Response<List<GetDepartmentListResponse>>>,
                                          IRequestHandler<GetDepartmentPaginatedListQuery, PaginatedResult<GetDepartmentPaginatedListResponse>>
    {
        #region Fields
        private readonly IStringLocalizer<SharedResources> _Localizer;
        private readonly IDepartmentService _departmentService;
        private readonly IStudentService _studentService;
        private readonly IMapper _mapper;
        #endregion

        #region Constructors
        public DepartmentQueryHandler(IStringLocalizer<SharedResources> Localizer,
                                      IDepartmentService departmentService,
                                      IMapper mapper,
                                      IStudentService studentService) : base(Localizer)
        {
            _Localizer = Localizer;
            _departmentService = departmentService;
            _mapper = mapper;
            _studentService = studentService;
        }
        #endregion

        #region Handle Functions
        public async Task<Response<GetDepartmentByIDResponse>> Handle(GetDepartmentByIDQuery request, CancellationToken cancellationToken)
        {
            var response = await _departmentService.GetDepartmentByIdWithInclude(request.Id);
            if (response == null) return NotFound<GetDepartmentByIDResponse>(_Localizer[SharedResourcesKeys.NotFound]);
            var mapper = _mapper.Map<GetDepartmentByIDResponse>(response);

            Expression<Func<Student, StudentResponse>> expression =
                e => new StudentResponse(e.StudID, e.Localize(e.NameAr, e.NameEn));
            var studentQuerable = _studentService.GetStudentByDepartmentIDQuerable(request.Id);
            var PaginatedList = await studentQuerable.Select(expression).ToPaginatedListAsync(request.StudentPageNumber, request.StudentPageSize);
            mapper.StudentList = PaginatedList;
            return Success(mapper);
        }

        public async Task<Response<List<GetDepartmentListResponse>>> Handle(GetDepartmentListQuery request, CancellationToken cancellationToken)
        {
            var departmentList = await _departmentService.GetDepartmentListAsync();
            var departmentListMapper = _mapper.Map<List<GetDepartmentListResponse>>(departmentList);
            return Success(departmentListMapper);
        }

        public async Task<PaginatedResult<GetDepartmentPaginatedListResponse>> Handle(GetDepartmentPaginatedListQuery request, CancellationToken cancellationToken)
        {
            Expression<Func<Department, GetDepartmentPaginatedListResponse>> expression =
                e => new GetDepartmentPaginatedListResponse(e.DID, e.Localize(e.DNameAr, e.DNameEn));
            var FilterQuery = _departmentService.FilterDepartmentPaginatedQuerable(request.OrderBy, request.Search);
            var PaginatedList = await FilterQuery.Select(expression).ToPaginatedListAsync(request.PageNumber, request.PageSize);
            return PaginatedList;
        }


        #endregion
    }
}
