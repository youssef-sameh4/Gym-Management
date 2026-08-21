using GymManagement.Core.Bases;
using GymManagement.Core.Features.Trainers.Quires.DTO;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagement.Core.Features.Trainers.Quires.Models
{
    public class GetAllTrainersQuires:IRequest<Response<List<GetAllTrainersDTO>>>
    {
      
    }
}
