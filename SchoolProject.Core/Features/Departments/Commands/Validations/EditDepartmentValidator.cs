using FluentValidation;
using Microsoft.Extensions.Localization;
using SchoolProject.Core.Features.Departments.Commands.Models;
using SchoolProject.Core.Resources;
using SchoolProject.Service.Abstracts;

namespace SchoolProject.Core.Features.Departments.Commands.Validations
{
    public class EditDepartmentValidator : AbstractValidator<EditDepartmentCommand>
    {
        #region Fields
        private readonly IDepartmentService _departmentService;
        private readonly IStringLocalizer<SharedResources> _Localizer;
        #endregion

        #region Constructors

        public EditDepartmentValidator(IDepartmentService departmentService, IStringLocalizer<SharedResources> Localizer)
        {
            _departmentService = departmentService;
            _Localizer = Localizer;
            ApplyValidationsRules();
            ApplyCustomValidationsRules();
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
        }
        public void ApplyCustomValidationsRules()
        {
            RuleFor(x => x.NameAr)
                .MustAsync(async (model, key, CancellationToken) => !await _departmentService.IsNameArExistExcludeSelf(key, model.Id))
                .WithMessage(_Localizer[SharedResourcesKeys.IsExist]);
            RuleFor(x => x.NameEn)
                .MustAsync(async (model, key, CancellationToken) => !await _departmentService.IsNameEnExistExcludeSelf(key, model.Id))
                .WithMessage(_Localizer[SharedResourcesKeys.IsExist]);

        }
        #endregion
    }
}
