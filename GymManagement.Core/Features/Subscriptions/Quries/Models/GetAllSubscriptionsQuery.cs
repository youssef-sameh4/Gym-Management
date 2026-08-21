using GymManagement.Core.Bases;
using GymManagement.Core.Features.Subscriptions.Quries.DTO;
using GymManagement.Data.Models;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagement.Core.Features.Subscriptions.Quries.Models
{
    public class GetAllSubscriptionsQuery: IRequest<Response<List<GetAllSubscriptionsDTO>>>
    {

    }
}
