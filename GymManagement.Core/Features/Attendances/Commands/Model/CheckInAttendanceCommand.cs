using GymManagement.Core.Bases;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagement.Core.Features.Attendances.Commands.CheckIn
{
    public class CheckInAttendanceCommand: IRequest<Response<string>>
    {
        public int MemberId { set; get; }


    }
}
