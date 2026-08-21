using GymManagement.Core.Bases;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagement.Core.Features.Subscriptions.Quries.Models
{
    public  class GetByIdSubscriptionQuery:IRequest<Response<DTO.GetByIdSubscriptionDTO>>
    {
        public int Id { set; get; }

        public GetByIdSubscriptionQuery(int id)
        {
            Id = id;
        }
    }
}
