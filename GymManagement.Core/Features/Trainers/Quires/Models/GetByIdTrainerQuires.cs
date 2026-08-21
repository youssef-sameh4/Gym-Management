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
    public  class GetByIdTrainerQuires:IRequest<Response<GetTrainerByIdDTO>>
    {
        public int Id { set; get; }

        public GetByIdTrainerQuires(int id)
        {
            Id = id;
        }
    }
}
