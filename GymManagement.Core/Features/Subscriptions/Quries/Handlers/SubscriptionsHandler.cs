using AutoMapper;
using GymManagement.Core.Bases;
using GymManagement.Core.Features.Subscriptions.Quries.DTO;
using GymManagement.Core.Features.Subscriptions.Quries.Models;
using GymManagement.Services.Interfaces;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagement.Core.Features.Subscriptions.Quries.Handlers
{
    public class SubscriptionsHandler : ResponseHandler,
        IRequestHandler<GetAllSubscriptionsQuery, Response<List<GetAllSubscriptionsDTO>>>,
        IRequestHandler<GetByIdSubscriptionQuery, Response<GetByIdSubscriptionDTO>>
    {
        private readonly ISubscriptionServices _subscriptionServices;
        private readonly IMapper _mapper;

        public SubscriptionsHandler(ISubscriptionServices subscriptionServices, IMapper mapper)
        {
            _subscriptionServices = subscriptionServices;
            _mapper = mapper;
        }

        public async Task<Response<List<GetAllSubscriptionsDTO>>> Handle(GetAllSubscriptionsQuery request, CancellationToken cancellationToken)
        {
            var Subscriptions = await _subscriptionServices.GetSubscriptionsAsync();
            foreach (var subscription in Subscriptions)
            {
                if (subscription.Status == SubscriptionStatus.Active &&
                    subscription.EndDate <= DateTime.UtcNow)
                {
                    subscription.Status = SubscriptionStatus.Expired;
                    await _subscriptionServices.UpdateSubscriptionAsync(subscription);
                }
            }
            var response = _mapper.Map<List<GetAllSubscriptionsDTO>>(Subscriptions);
            return Success(response);
        }

        public async Task<Response<GetByIdSubscriptionDTO>> Handle(GetByIdSubscriptionQuery request, CancellationToken cancellationToken)
        {
            var subscription = await _subscriptionServices.GetSubscriptionByIdAsync(request.Id);
            if(subscription==null)
            {
                return NotFound<GetByIdSubscriptionDTO>("subscription Not Fount");
            }
            if (subscription.Status == SubscriptionStatus.Active &&
            subscription.EndDate <= DateTime.UtcNow)
            {
                subscription.Status = SubscriptionStatus.Expired;
                await _subscriptionServices.UpdateSubscriptionAsync(subscription);
            }
            var response = _mapper.Map<GetByIdSubscriptionDTO>(subscription);
            return Success(response);
        }
    }
}
