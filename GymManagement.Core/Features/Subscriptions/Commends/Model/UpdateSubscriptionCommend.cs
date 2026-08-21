using GymManagement.Core.Bases;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagement.Core.Features.Subscriptions.Commends.Model
{
    public  class UpdateSubscriptionCommend:IRequest<Response<string>>
    {
        public UpdateSubscriptionCommend(int id, DateTime startDate, DateTime endDate, decimal price, int memberId)
        {
            Id = id;
            StartDate = startDate;
            EndDate = endDate;
            Price = price;
            MemberId = memberId;
        }

        public int Id { set; get; }
        public DateTime StartDate { set; get; }
        public DateTime EndDate { set; get; }
        public decimal Price { set; get; }

        public int MemberId { set; get; }
    }
}
