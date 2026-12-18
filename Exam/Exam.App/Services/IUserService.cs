using Exam.App.Domain;
using Exam.App.Services.Dtos;

namespace Exam.App.Services;

public interface IUserService
{
    Task<PaginatedListDto<UserSummaryDto>> GetAllUsersAsync(int page, int pageSize, int? skillId);
}
