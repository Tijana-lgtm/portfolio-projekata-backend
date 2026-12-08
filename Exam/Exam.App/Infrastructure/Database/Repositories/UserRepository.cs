using Exam.App.Domain;
using Exam.App.Domain.Repositories;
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
    public async Task<PaginatedList<ApplicationUser>> GetAllAsync(int page, int pageSize)
    {
        var userRoleIds = _context.Roles
            .Where(r => r.Name == "User")
            .Select(r => r.Id);

        var userIds = _context.UserRoles
            .Where(ur => userRoleIds.Contains(ur.RoleId))
            .Select(ur => ur.UserId);

        var query = _context.Users
            .Where(u => userIds.Contains(u.Id));

        var totalCount = await query.CountAsync();

        var items = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return new PaginatedList<ApplicationUser>(items, page, pageSize, totalCount);
    }
}
