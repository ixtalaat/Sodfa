using Sodfa.Api.Entities;

namespace Sodfa.Api.Services;

public interface IMemberService
{
    Task<IEnumerable<ApplicationUser>> GetAllMembersAsync(CancellationToken cancellationToken);
    Task<ApplicationUser> GetMemberByIdAsync(string id, CancellationToken cancellationToken);
}
