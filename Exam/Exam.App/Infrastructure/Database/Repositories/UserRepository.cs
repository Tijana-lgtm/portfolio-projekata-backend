using Exam.App.Domain;
using Exam.App.Domain.Repositories;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;

namespace Exam.App.Infrastructure.Database.Repositories;

public class UserRepository : IUserRepository
{
    private readonly AppDbContext _context;

    public UserRepository(AppDbContext context)
    {
        _context = context;
    }

    //Izmena za 3. tacku
    public async Task<PaginatedList<UserSummary>> GetAllAsync(int page, int pageSize, int? skillId)
    {

        var userRoleIds = _context.Roles
            .Where(r => r.Name == "User")
            .Select(r => r.Id);

        var userIds = _context.UserRoles
            .Where(ur => userRoleIds.Contains(ur.RoleId))
            .Select(ur => ur.UserId);
        
        if (skillId.HasValue)
        {
            var skillUserIds = _context.Projects
                .Where(p => p.Status == ProjectStatus.Completed)
                .Where(p => p.SkillList.Any(ps => ps.SkillId == skillId.Value))
                .Select(p => p.UserId);

            userIds = userIds.Where(id => skillUserIds.Contains(id));
        }

        var query = _context.Users
            .Where(u => userIds.Contains(u.Id))
            .Select(u => new UserSummary
            {
                Id = u.Id,
                Name = u.Name,
                Surname = u.Surname,
                CompletedCount = _context.Projects.Count(p => p.UserId == u.Id && p.Status == ProjectStatus.Completed),
                InProgressCount = _context.Projects.Count(p => p.UserId == u.Id && p.Status == ProjectStatus.Published),
                LastCompletedAt = _context.Projects
                    .Where(p => p.UserId == u.Id && p.Status == ProjectStatus.Completed)
                    .Max(p => p.CompletedAt)
            })
            .OrderByDescending(u => u.CompletedCount)
            .ThenByDescending(u => u.InProgressCount);

        var totalCount = await query.CountAsync();
        var items = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return new PaginatedList<UserSummary>(items, page, pageSize, totalCount);
    }
}
