using GymManagement.Core.Bases;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagement.Core.Features.Trainers.Commends.Models
{
    public  class DeleteTrainerCommend:IRequest<Response<string>>
    {
        public int Id { set; get; }

        public DeleteTrainerCommend(int id)
        {
            Id = id;
        }
    }
}
