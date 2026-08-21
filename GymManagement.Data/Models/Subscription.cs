using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagement.Data.Models
{
    public class Subscription
    {
        public int Id { set; get; }
        public DateTime StartDate { set; get; }
        public DateTime EndDate { set; get; }
        public SubscriptionStatus Status { set; get; }
        public decimal Price { set; get; }

        public int MemberId { set; get; }
        public Member Member{ set; get; }
    }
}
