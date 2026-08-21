using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagement.Core.Features.Mapping.Subscriptions
{
    public partial class SubscriptionProfile:Profile
    {
        public SubscriptionProfile()
        {
            GetAllSubscriptionMapping();
            GetByIdSubscriptionMapping();
            AddSubscriptionMapping();
            DeleteSubscriptionMapping();
            UpdateSubscriptionMapping();
        }
    }
}
