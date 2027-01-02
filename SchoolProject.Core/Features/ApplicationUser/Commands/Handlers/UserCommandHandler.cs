using AutoMapper;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Localization;
using SchoolProject.Core.Bases;
using SchoolProject.Core.Features.ApplicationUser.Commands.Models;
using SchoolProject.Core.Resources;
using SchoolProject.Domain.Entities.Identity;

namespace SchoolProject.Core.Features.ApplicationUser.Commands.Handlers
{
    public class UserCommandHandler : ResponseHandler,
                                         IRequestHandler<AddUserCommand, Response<string>>
    {

        #region
        private readonly IStringLocalizer<SharedResources> _Localizer;
        private readonly IMapper _mapper;
        private readonly UserManager<User> _userManager;
        #endregion

        #region
        public UserCommandHandler(IMapper mapper,
                                  UserManager<User> userManager,
                                  IStringLocalizer<SharedResources> Localizer) : base(Localizer)
        {
            _Localizer = Localizer;
            _mapper = mapper;
            _userManager = userManager;
        }
        #endregion

        #region Handle Functions
        public async Task<Response<string>> Handle(AddUserCommand request, CancellationToken cancellationToken)
        {
            var userEmail = await _userManager.FindByEmailAsync(request.Email);
            if (userEmail != null) return BadRequest<string>(_Localizer[SharedResourcesKeys.EmailIsExist]);

            var userName = await _userManager.FindByNameAsync(request.UserName);
            if (userName != null) return BadRequest<string>(_Localizer[SharedResourcesKeys.NameIsExist]);

            var userMapping = _mapper.Map<User>(request);

            var createUser = await _userManager.CreateAsync(userMapping, request.Password);
            if (!createUser.Succeeded)
                return BadRequest<string>(createUser.Errors.FirstOrDefault().Description);

            return Created<string>(_Localizer[SharedResourcesKeys.Created]);
        }
        #endregion

    }
}
