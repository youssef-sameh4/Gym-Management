using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagement.Core.Features.Subscriptions.Quries.DTO
{
    public class GetByIdSubscriptionDTO
    {
        public int Id { set; get; }
        public DateTime StartDate { set; get; }
        public DateTime EndDate { set; get; }
        public SubscriptionStatus Status { set; get; }
        public decimal Price { set; get; }
        public string MemberName { set; get; }
    }
}
