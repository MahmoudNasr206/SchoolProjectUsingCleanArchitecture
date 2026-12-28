using FluentValidation;
using Microsoft.Extensions.Localization;
using SchoolProject.Core.Features.Students.Commands.Models;
using SchoolProject.Core.Resources;
using SchoolProject.Service.Abstracts;

namespace SchoolProject.Core.Features.Students.Commands.Validations
{
    public class AddStudentValidator : AbstractValidator<AddStudentCommand>
    {
        #region Fields
        private readonly IStudentService _studentService;
        private readonly IStringLocalizer<SharedResources> _Localizer;
        private readonly IDepartmentService _departmentService;

        #endregion

        #region Constructors

        public AddStudentValidator(IStudentService studentService,
                                    IStringLocalizer<SharedResources> Localizer,
                                    IDepartmentService departmentService)
        {
            _studentService = studentService;
            _Localizer = Localizer;
            ApplyValidationsRules();
            ApplyCustomValidationsRules();
            _departmentService = departmentService;
        }
        #endregion

        #region Actions
        public void ApplyValidationsRules()
        {
            RuleFor(x => x.NameAr)
                .NotEmpty().WithMessage(_Localizer[SharedResourcesKeys.NotEmpty])
                .NotNull().WithMessage(_Localizer[SharedResourcesKeys.NotNull]);
            RuleFor(x => x.NameEn)
                .NotEmpty().WithMessage(_Localizer[SharedResourcesKeys.NotEmpty])
                .NotNull().WithMessage(_Localizer[SharedResourcesKeys.NotNull]);

            RuleFor(x => x.Address)
                .NotEmpty().WithMessage(_Localizer[SharedResourcesKeys.NotEmpty])
                .NotNull().WithMessage(_Localizer[SharedResourcesKeys.NotNull]);

            RuleFor(x => x.DepartmentId)
               .NotEmpty().WithMessage(_Localizer[SharedResourcesKeys.NotEmpty])
               .NotNull().WithMessage(_Localizer[SharedResourcesKeys.NotNull]);
        }
        public void ApplyCustomValidationsRules()
        {
            RuleFor(x => x.NameAr)
                .MustAsync(async (key, CancellationToken) => !await _studentService.IsNameArExist(key))
                .WithMessage(_Localizer[SharedResourcesKeys.IsExist]);
            RuleFor(x => x.NameEn)
                .MustAsync(async (key, CancellationToken) => !await _studentService.IsNameEnExist(key))
                .WithMessage(_Localizer[SharedResourcesKeys.IsExist]);
            RuleFor(x => x.DepartmentId)
               .MustAsync(async (key, CancellationToken) => await _departmentService.IsDepartmentIdExist(key))
               .WithMessage(_Localizer[SharedResourcesKeys.DepartmentIdIsNotExist]);

        }
        #endregion
    }
}
