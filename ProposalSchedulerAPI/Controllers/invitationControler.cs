
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProposalSchedulerAPI.Contracts;
using ProposalSchedulerAPI.Data;
using ProposalSchedulerAPI.Models;

namespace ProposalSchedulerAPI.Controllers;

[Route("api/[controller]")]
[ApiController]
public class invitationController : ControllerBase
{
    IinvitationService invitionService;
    public invitationController(IinvitationService invitionS)
    {
        invitionService = invitionS;
    }

    [HttpPut("CreateNewInvitation")]
    public IActionResult CreateNewInvitation([FromBody] invitationModel invitation)
    {
        int invitationId = invitionService.CreateNewInvitation(invitation);
        return Ok(invitationId);

    }
    [HttpGet("GetAllInvitations")]
    public IActionResult GetAllInvitations()
    {
        return Ok(invitionService.GetAllInvitations());
    }
}
