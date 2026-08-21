using GymManagement.Core.Bases;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagement.Core.Features.Subscriptions.Commends.Model
{
    public class AddSubscriptionCommend:IRequest<Response<string>>
    {
        public AddSubscriptionCommend(DateTime startDate, DateTime endDate, decimal price, int memberId)
        {
        
            StartDate = startDate;
            EndDate = endDate;
            Price = price;
            MemberId = memberId;
        }

        public DateTime StartDate { set; get; }
        public DateTime EndDate { set; get; }
        public decimal Price { set; get; }

        public int MemberId { set; get; }
    }
}
