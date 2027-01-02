using FluentValidation;
using Microsoft.Extensions.Localization;
using SchoolProject.Core.Features.ApplicationUser.Commands.Models;
using SchoolProject.Core.Resources;

namespace SchoolProject.Core.Features.ApplicationUser.Commands.Validations
{
    public class AddUserValidator : AbstractValidator<AddUserCommand>
    {
        #region Fields
        private readonly IStringLocalizer<SharedResources> _Localizer;

        #endregion

        #region Constructors
        public AddUserValidator(IStringLocalizer<SharedResources> Localizer)
        {
            _Localizer = Localizer;
            ApplyValidationsRules();
            ApplyCustomValidationsRules();
        }
        #endregion

        #region Actions
        public void ApplyValidationsRules()
        {
            RuleFor(x => x.FullName)
                .NotEmpty().WithMessage(_Localizer[SharedResourcesKeys.NotEmpty])
                .NotNull().WithMessage(_Localizer[SharedResourcesKeys.NotNull]);

            RuleFor(x => x.UserName)
                .NotEmpty().WithMessage(_Localizer[SharedResourcesKeys.NotEmpty])
                .NotNull().WithMessage(_Localizer[SharedResourcesKeys.NotNull]);

            RuleFor(x => x.Email)
                .NotEmpty().WithMessage(_Localizer[SharedResourcesKeys.NotEmpty])
                .NotNull().WithMessage(_Localizer[SharedResourcesKeys.NotNull]);

            RuleFor(x => x.Password)
               .NotEmpty().WithMessage(_Localizer[SharedResourcesKeys.NotEmpty])
               .NotNull().WithMessage(_Localizer[SharedResourcesKeys.NotNull]);

            RuleFor(x => x.ConfirmPassword)
               .Equal(x => x.Password).WithMessage(_Localizer[SharedResourcesKeys.PasswordNotEqualConfirmPassword]);


        }
        public void ApplyCustomValidationsRules()
        {

        }

        #endregion
    }
}
