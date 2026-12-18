namespace Exam.App.Domain.Repositories;

public interface IUserRepository
{
    Task<PaginatedList<UserSummary>> GetAllAsync(int page, int pageSize, int? skillId);
}
