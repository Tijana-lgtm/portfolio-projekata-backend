using AutoMapper;
using Exam.App.Services.Dtos;
using Exam.App.Domain.Repositories;

namespace Exam.App.Services
{
    public class SkillService : ISkillService
    {
        private readonly ISkillRepository _skillRepository;
        private readonly IMapper _mapper;

        public SkillService (ISkillRepository skillRepository, IMapper mapper)
        {
            _skillRepository = skillRepository;
            _mapper = mapper;
        }

        public async Task <List<SkillDto>> GetAllAsync ()
        {
            var skill = await _skillRepository.GetAllAsync();
            return _mapper.Map <List<SkillDto>> (skill);
        }
    }
}
