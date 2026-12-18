using AutoMapper;
using Exam.App.Domain;
using Exam.App.Domain.Repositories;
using Exam.App.Services.Dtos;

namespace Exam.App.Services;

public class UserService : IUserService
{
    private readonly IUserRepository _userRepository;
    private readonly IMapper _mapper;

    public UserService(IUserRepository userRepository, IMapper mapper)
    {
        _userRepository = userRepository;
        _mapper = mapper;
    }


    public async Task<PaginatedListDto<UserSummaryDto>> GetAllUsersAsync(int page, int pageSize, int? skillId) {
        
        var paginatedUsers =await _userRepository.GetAllAsync(page,pageSize, skillId);

        var userDtos = _mapper.Map<List<UserSummaryDto>>(paginatedUsers.Items);

        return new PaginatedListDto<UserSummaryDto> ( userDtos, paginatedUsers.Page, paginatedUsers.PageSize, paginatedUsers.TotalCount);
    }
}
