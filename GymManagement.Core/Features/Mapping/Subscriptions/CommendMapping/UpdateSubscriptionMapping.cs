using GymManagement.Core.Features.Subscriptions.Commends.Model;
using GymManagement.Data.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagement.Core.Features.Mapping.Subscriptions
{
    public partial class SubscriptionProfile 
    {
        public void UpdateSubscriptionMapping()
        {
            CreateMap<UpdateSubscriptionCommend ,Subscription >();
        }
    }
}
