using Microsoft.EntityFrameworkCore;
using Sodfa.Api.Data;
using Sodfa.Api.Entities;

namespace Sodfa.Api.Services;

public class MemberService(ApplicationDbContext context) : IMemberService
{
    private readonly ApplicationDbContext _context = context;

    public async Task<IEnumerable<ApplicationUser>> GetAllMembersAsync(CancellationToken cancellationToken)
    {
        return await _context.Users.AsNoTracking().ToListAsync(cancellationToken);
    }

    public async Task<ApplicationUser> GetMemberByIdAsync(string id, CancellationToken cancellationToken)
    {
        var member = await _context.Users.FindAsync(id, cancellationToken);
        return member!;
    }
}
