using GymManagement.Data.Models;
using GymManagement.Infrastructure.Interfaces;
using GymManagement.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagement.Services.Services
{
    public class SubscriptionServices : ISubscriptionServices
    {
        private readonly ISubscriptionRepository _subscriptionRepo;

        public SubscriptionServices(ISubscriptionRepository subscriptionRepo)
        {
            _subscriptionRepo = subscriptionRepo;
        }

        public async Task<string> CreatesubScriptionAsync(Subscription subscription)
        {
          
            await _subscriptionRepo.AddAsync(subscription);
            return "Success";
        }

        public async Task<string> DeletSubscriptionAsync(int Id)
        {
            var subscriptionDb =await _subscriptionRepo.GetByIdAsync(Id);
            if (subscriptionDb == null)
            {
                return "Exist";
            }
            await _subscriptionRepo.DeleteAsync(subscriptionDb);
            return "Success";
        }

        public async Task<Subscription> GetSubscriptionByIdAsync(int Id)
        {
            var subscriptionDb = await _subscriptionRepo.GetByIdAsync(Id);
            return subscriptionDb;
        }

        public async Task<Subscription> GetSubscriptionByMemberIdAsync(int memberId)
        {
            return await _subscriptionRepo.GetSubscriptionByMemberIdAsync(memberId);
        }

        public async Task<List<Subscription>> GetSubscriptionsAsync()
        {
            return await _subscriptionRepo.GetAllSubscriptions();
        }

        public async Task<string> UpdateSubscriptionAsync(Subscription subscription)
        {
            var subscriptionDb = await _subscriptionRepo.GetByIdAsync(subscription.Id);
            if (subscriptionDb == null)
            {
                return "Exist";
            }
            subscriptionDb.StartDate = subscription.StartDate;
            subscriptionDb.EndDate = subscription.EndDate;
            subscriptionDb.Status = subscription.Status;
            subscriptionDb.MemberId = subscription.MemberId;
            subscriptionDb.Price = subscription.Price;
            await _subscriptionRepo.UpdateAsync(subscriptionDb);
            return "Success";
        }
    }
}
