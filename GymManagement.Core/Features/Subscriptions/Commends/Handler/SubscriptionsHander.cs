using AutoMapper;
using GymManagement.Core.Bases;
using GymManagement.Core.Features.Subscriptions.Commends.Model;
using GymManagement.Core.Features.Subscriptions.Quries.DTO;
using GymManagement.Core.Features.Subscriptions.Quries.Models;
using GymManagement.Data.Models;
using GymManagement.Services.Interfaces;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagement.Core.Features.Subscriptions.Commends.Handler
{
    public class SubscriptionsHander : ResponseHandler,
        IRequestHandler<AddSubscriptionCommend, Response<string>>,
          IRequestHandler<DeleteSubscriptionCommend, Response<string>>,
          IRequestHandler<UpdateSubscriptionCommend, Response<string>>
      
    {
        private readonly ISubscriptionServices _subscriptionServices;
        private readonly IMapper _mapper;

        public SubscriptionsHander(ISubscriptionServices subscriptionServices, IMapper mapper)
        {
            _subscriptionServices = subscriptionServices;
            _mapper = mapper;
        }

        public async Task<Response<string>> Handle(AddSubscriptionCommend request, CancellationToken cancellationToken)
        {
            var subscriptionMap = _mapper.Map<Subscription>(request);
            subscriptionMap.Status = SubscriptionStatus.Active;
            var result = await _subscriptionServices.CreatesubScriptionAsync(subscriptionMap);
            if (result != "Success")
            {
                return BadRequest<string>();
            }
            return Created("Subscription Created Successfully");
        }

        public async Task<Response<string>> Handle(UpdateSubscriptionCommend request, CancellationToken cancellationToken)
        {
            var subscriptionMap = _mapper.Map<Subscription>(request);
            var result = await _subscriptionServices.UpdateSubscriptionAsync(subscriptionMap);
            if (result == "Exist")
            {
                return NotFound<string>("Subscription NotFound");
            }
            else if (result == "Success")
            {
                return Success("Subscription Updated Successfully");
            }
            else
                return BadRequest<string>();

        }

        public async  Task<Response<string>> Handle(DeleteSubscriptionCommend request, CancellationToken cancellationToken)
        {
            var result = await _subscriptionServices.DeletSubscriptionAsync(request.Id);
            if (result == "Exist")
            {
                return NotFound<string>("Subscription NotFound");
            }
            else if (result == "Success")
            {
                return Success("Subscription Deleted Successfully");
            }
            else
                return BadRequest<string>();
        }

      
        

        
    }
}
