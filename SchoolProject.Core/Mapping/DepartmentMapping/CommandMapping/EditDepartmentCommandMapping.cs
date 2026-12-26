using SchoolProject.Core.Features.Departments.Commands.Models;
using SchoolProject.Domain.Entities;

namespace SchoolProject.Core.Mapping.DepartmentMapping
{
    public partial class DepartmentProfile
    {
        public void EditDepartmentCommandMapping()
        {
            CreateMap<EditDepartmentCommand, Department>()
                    .ForMember(dest => dest.DNameAr, opt => opt.MapFrom(src => src.NameAr))
                    .ForMember(dest => dest.DNameEn, opt => opt.MapFrom(src => src.NameEn));
            //.ForMember(dest => dest.DID, opt => opt.MapFrom(src => src.Id));


        }
    }
}
