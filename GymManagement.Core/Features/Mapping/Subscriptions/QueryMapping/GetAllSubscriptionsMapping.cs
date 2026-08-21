using GymManagement.Core.Features.Members.Quries.DTO;
using GymManagement.Core.Features.Subscriptions.Quries.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GymManagement.Data.Models;

namespace GymManagement.Core.Features.Mapping.Subscriptions
{
    public partial class SubscriptionProfile
    {
        public void GetAllSubscriptionMapping()
        {
            CreateMap<Subscription, GetAllSubscriptionsDTO>()
                .ForMember(
                    dest => dest.MemberName,
                    opt => opt.MapFrom(src => src.Member.FullName)
                )
                .ForMember(
                    dest => dest.Status,
                    opt => opt.MapFrom(src => src.Status.ToString())
                );
        }
    }
}
