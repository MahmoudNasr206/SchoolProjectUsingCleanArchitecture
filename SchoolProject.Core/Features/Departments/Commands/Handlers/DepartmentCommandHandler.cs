using AutoMapper;
using MediatR;
using Microsoft.Extensions.Localization;
using SchoolProject.Core.Bases;
using SchoolProject.Core.Features.Departments.Commands.Models;
using SchoolProject.Core.Resources;
using SchoolProject.Domain.Entities;
using SchoolProject.Domain.Helpers;
using SchoolProject.Service.Abstracts;

namespace SchoolProject.Core.Features.Departments.Commands.Handlers
{
    public class DepartmentCommandHandler : ResponseHandler,
                                         IRequestHandler<AddDepartmentCommand, Response<string>>,
                                         IRequestHandler<EditDepartmentCommand, Response<string>>,
                                         IRequestHandler<DeleteDepartmentCommand, Response<string>>


    {
        #region Fields
        private readonly IDepartmentService _departmentService;
        private readonly IMapper _mapper;
        private readonly IStringLocalizer<SharedResources> _Localizer;

        #endregion

        #region Constructors
        public DepartmentCommandHandler(IDepartmentService departmentService,
                                     IMapper mapper,
                                     IStringLocalizer<SharedResources> Localizer) : base(Localizer)
        {
            _departmentService = departmentService;
            _mapper = mapper;
            _Localizer = Localizer;

        }
        #endregion

        #region Handle Functions
        public async Task<Response<string>> Handle(AddDepartmentCommand request, CancellationToken cancellationToken)
        {
            var departmentmapper = _mapper.Map<Department>(request);

            var result = await _departmentService.AddAsync(departmentmapper);

            if (result == "Success") return Created<string>(_Localizer[SharedResourcesKeys.Created]);
            else return BadRequest<string>();
        }

        public async Task<Response<string>> Handle(EditDepartmentCommand request, CancellationToken cancellationToken)
        {
            var department = await _departmentService.GetDepartmentById(request.Id);
            if (department == null) return NotFound<string>(_Localizer[SharedResourcesKeys.NotFound]);
            var departmentmapper = _mapper.Map(request, department);
            var result = await _departmentService.EditAsync(departmentmapper);
            if (result == "Success") return Success<string>(_Localizer[SharedResourcesKeys.Created] + $": {departmentmapper.DID}");
            else return BadRequest<string>();
        }

        public async Task<Response<string>> Handle(DeleteDepartmentCommand request, CancellationToken cancellationToken)
        {
            var department = await _departmentService.GetDepartmentById(request.Id);
            if (department == null) return NotFound<string>(_Localizer[SharedResourcesKeys.NotFound]);
            var result = await _departmentService.DeleteAsync(department);
            //if (result == "Success") return Deleted<string>(_Localizer[SharedResourcesKeys.Deleted] + $":{request.Id}");
            //else return BadRequest<string>();
            switch (result)
            {
                case DeleteDepartmentEnum.Success:
                    return Deleted<string>(
                        _Localizer[SharedResourcesKeys.Deleted] + $":{request.Id}");

                case DeleteDepartmentEnum.HasRelatedData:
                    return Conflict<string>(
                        _Localizer[SharedResourcesKeys.HasRelatedData]);

                default:
                    return BadRequest<string>();
            }
            #endregion
        }
    }
}
