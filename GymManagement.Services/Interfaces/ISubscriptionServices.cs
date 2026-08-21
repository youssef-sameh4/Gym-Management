using GymManagement.Data.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagement.Services.Interfaces
{
    public interface ISubscriptionServices
    {
        Task<List<Subscription>> GetSubscriptionsAsync();
        Task<Subscription> GetSubscriptionByIdAsync(int Id);
        Task<string> CreatesubScriptionAsync(Subscription subscription);
        Task<string> UpdateSubscriptionAsync(Subscription subscription);
        Task<string> DeletSubscriptionAsync(int Id);
        Task<Subscription> GetSubscriptionByMemberIdAsync(int memberId);
    }
}
