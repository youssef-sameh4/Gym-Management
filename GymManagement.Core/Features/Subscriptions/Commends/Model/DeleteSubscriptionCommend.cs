using GymManagement.Core.Bases;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagement.Core.Features.Subscriptions.Commends.Model
{
    public class DeleteSubscriptionCommend : IRequest<Response<string>>
    {
        public int Id { set; get; }

        public DeleteSubscriptionCommend(int id)
        {
            Id = id;
        }
    }
}
