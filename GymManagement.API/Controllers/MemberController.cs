using GymManagement.Core.Features.Members.Commends.Models;
using GymManagement.Core.Features.Members.Quries.Models;
using GymManagement.Data.AppMetaData;
using GymManagement.Data.Models;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace GymManagement.API.Controllers
{
    
    [ApiController]
    public class MemberController : ControllerBase
    {
        private readonly IMediator _mediator;

        public MemberController(IMediator mediator)
        {
            _mediator = mediator;
        }
        [HttpGet(Router.Member.List)]

        public async Task<IActionResult> GetMembers()
        {
            var response = await _mediator.Send(new GetMembers());
            return Ok(response);
        }
        [HttpGet(Router.Member.GetById)]

        public async Task<IActionResult> GetMemberById([FromRoute] int Id)
        {
            var response = await _mediator.Send(new GetMemberById(Id));
            return Ok(response);
        }
        [HttpPost(Router.Member.Create)]

        public async Task<IActionResult> CreateMember([FromBody] AddMemberCommends member)
        {
            var response = await _mediator.Send(member);
            return Ok(response);
        }
        [HttpDelete(Router.Member.Delete)]

        public async Task<IActionResult> DeleteMember([FromRoute] int Id)
        {
            var response = await _mediator.Send(new DeleteMemberCommends(Id));
            return Ok(response);
        }
        [HttpPut(Router.Member.Update)]

        public async Task<IActionResult> UpdateMember([FromBody] UpdateMemberCommends member)
        {
            var response = await _mediator.Send(member);
            return Ok(response);
        }
    }
}
