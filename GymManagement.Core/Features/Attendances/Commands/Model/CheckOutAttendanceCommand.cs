using GymManagement.Core.Bases;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagement.Core.Features.Attendances.Commands.Model
{
    public class CheckOutAttendanceCommand:IRequest<Response<string>>
    {
        public int MemberId { set; get; }

        public CheckOutAttendanceCommand(int id)
        {
            MemberId = id;
        }
    }
}
