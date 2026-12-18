using AutoMapper;
using Exam.App.Domain;
using Exam.App.Services.Dtos;

namespace Exam.App.Services.Mappers
{
    public class MappingProfile: Profile
    {
        public MappingProfile()
        {
            CreateMap<ApplicationUser, ProfileDto>();
            CreateMap<Project, ProjectDto>()
                .ForMember (d=>d.SkillNames, opt =>opt.MapFrom (s => s.SkillList.Select(ps => ps.Skill.Name)));
            CreateMap<UserSummary, UserSummaryDto>();
            CreateMap<Skill, SkillDto>();
        }
    }
}
