using Microsoft.AspNetCore.Mvc;
using Sodfa.Api.Services;

namespace Sodfa.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class MembersController(IMemberService memberService) : ControllerBase
{
    private readonly IMemberService _memberService = memberService;

    [HttpGet]
    public async Task<IActionResult> GetAllMembers(CancellationToken cancellationToken)
    {
        var members = await _memberService.GetAllMembersAsync(cancellationToken);
        return Ok(members);
    }
    [HttpGet("{id}")]
    public async Task<IActionResult> GetMemberById(string id, CancellationToken cancellationToken)
    {
        var member = await _memberService.GetMemberByIdAsync(id, cancellationToken);
        if (member == null)
        {
            return NotFound();
        }
        return Ok(member);
    }
}
