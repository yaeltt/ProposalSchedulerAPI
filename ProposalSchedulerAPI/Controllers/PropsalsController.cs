using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProposalSchedulerAPI.Contracts;
using ProposalSchedulerAPI.Data;
using ProposalSchedulerAPI.Models;
using ProposalSchedulerAPI.Services1;

namespace ProposalSchedulerAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PropsalsController : Controller
    {
        IProposalService proposalService;
        public PropsalsController(IProposalService ProposalS)
        {
            proposalService = ProposalS;
        }

        [HttpGet("GetAllPropsals")]
        public IActionResult GetAllPropsals()
        {
            return Ok(proposalService.GetAllPropsals());
        }

        [HttpGet("getImagesById")]
        public IActionResult getImagesById(int id)
        {
            return Ok(proposalService.getImagesById(id));
        }

        [HttpGet("GetPropById")]
        public IActionResult GetPropById(int id)
        {
            return Ok(proposalService.GetPropById(id));
        }
       

    }
}



