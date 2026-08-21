using GymManagement.Data.Models;
using GymManagement.Infrastructure.Context;
using GymManagement.Infrastructure.InfrastructureBases;
using GymManagement.Infrastructure.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagement.Infrastructure.Repositories
{
    public class SubscriptionRepository : GenericRepositoryAsync<Subscription>, ISubscriptionRepository
    {
        private readonly DbSet<Subscription> _subscriptions;

        public SubscriptionRepository(AppDbContext context) : base(context)
        {
            _subscriptions = context.Set<Subscription>();
        }
        public async Task<List<Subscription>> GetAllSubscriptions()
        {
            return await _subscriptions.Include(n=>n.Member).ToListAsync();
        }

        public async Task<Subscription> GetSubscriptionByMemberIdAsync(int memberId)
        {
            return await _subscriptions.Include(m => m.Member).Where(m => m.MemberId == memberId).FirstOrDefaultAsync();
        }
    }
}
