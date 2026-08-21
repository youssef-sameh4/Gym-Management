using GymManagement.Core.Features.Subscriptions.Commends.Model;
using GymManagement.Core.Features.Subscriptions.Quries.Models;
using GymManagement.Data.AppMetaData;
using GymManagement.Data.Models;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace GymManagement.API.Controllers
{
 
    [ApiController]
    public class SubscriptionsController : ControllerBase
    {
        private readonly IMediator _mediator;

        public SubscriptionsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet(Router.Subscription.List)]
        public async Task<IActionResult> GetAllSubscriptions()
        {
            var response = await _mediator.Send(new GetAllSubscriptionsQuery());
            return Ok(response);
        }
        [HttpGet(Router.Subscription.GetById)]
        public async Task<IActionResult> GetByIdSubscriptions(int Id)
        {
            var response = await _mediator.Send( new GetByIdSubscriptionQuery(Id));
            return Ok(response);
        }
        [HttpPost(Router.Subscription.Create)]
        public async Task<IActionResult> GetByIdSubscriptions([FromBody] AddSubscriptionCommend subscription )
        {
            var response = await _mediator.Send(subscription);
            return Ok(response);
        }
        [HttpPut(Router.Subscription.Update)]
        public async Task<IActionResult> GetByIdSubscriptions(UpdateSubscriptionCommend subscription)
        {
            var response = await _mediator.Send(subscription);
            return Ok(response);
        }
        [HttpDelete(Router.Subscription.Delete)]
        public async Task<IActionResult> GetByIdSubscriptions(DeleteSubscriptionCommend subscription)
        {
            var response = await _mediator.Send(subscription);
            return Ok(response);
        }
    }
}
