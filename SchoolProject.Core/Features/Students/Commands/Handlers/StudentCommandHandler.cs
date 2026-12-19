using AutoMapper;
using MediatR;
using Microsoft.Extensions.Localization;
using SchoolProject.Core.Bases;
using SchoolProject.Core.Features.Students.Commands.Models;
using SchoolProject.Core.Resources;
using SchoolProject.Domain.Entities;
using SchoolProject.Service.Abstracts;


namespace SchoolProject.Core.Features.Students.Commands.Handlers
{
    public class StudentCommandHandler : ResponseHandler,
                                         IRequestHandler<AddStudentCommand, Response<string>>,
                                         IRequestHandler<EditStudentCommand, Response<string>>,
                                         IRequestHandler<DeleteStudentCommand, Response<string>>
    {
        #region Fields
        private readonly IStudentService _studentService;
        private readonly IMapper _mapper;
        private readonly IStringLocalizer<SharedResources> _Localizer;

        #endregion

        #region Constructors
        public StudentCommandHandler(IStudentService studentService,
                                     IMapper mapper,
                                     IStringLocalizer<SharedResources> Localizer) : base(Localizer)
        {
            _studentService = studentService;
            _mapper = mapper;
            _Localizer = Localizer;

        }
        #endregion

        #region Handle Functions
        public async Task<Response<string>> Handle(AddStudentCommand request, CancellationToken cancellationToken)
        {
            var studentmapper = _mapper.Map<Student>(request);

            var result = await _studentService.AddAsync(studentmapper);

            if (result == "Success") return Created("Added Successfully");
            else return BadRequest<string>();
        }

        public async Task<Response<string>> Handle(EditStudentCommand request, CancellationToken cancellationToken)
        {
            var student = await _studentService.GetByIDAsync(request.Id);
            if (student == null) return NotFound<string>("Student Not Found");
            var studentmapper = _mapper.Map<Student>(request);
            var result = await _studentService.EditAsync(studentmapper);
            if (result == "Success") return Success($"Edit Successfully: {studentmapper.StudID}");
            else return BadRequest<string>();
        }

        public async Task<Response<string>> Handle(DeleteStudentCommand request, CancellationToken cancellationToken)
        {
            var student = await _studentService.GetByIDAsync(request.Id);
            if (student == null) return NotFound<string>("Student Not Found");
            var result = await _studentService.DeleteAsync(student);
            if (result == "Success") return Deleted<string>($"Deleted Successfully: {request.Id}");
            else return BadRequest<string>();


        }
        #endregion

    }
}
