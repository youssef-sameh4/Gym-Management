using GymManagement.Core.Bases;
using GymManagement.Core.Features.Attendances.Commands.CheckIn;
using GymManagement.Core.Features.Attendances.Commands.Model;
using GymManagement.Data.Models;
using GymManagement.Services.Interfaces;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagement.Core.Features.Attendances.Commands.Handler
{
    public class CheckInAttendanceHandler : ResponseHandler, IRequestHandler<CheckInAttendanceCommand, Response<string>>,
        IRequestHandler<CheckOutAttendanceCommand, Response<string>>
    {
        private readonly IMemberServices _memberServices;
        private readonly ISubscriptionServices _subscriptionServices;
        private readonly IAttendanceServices _attendanceServices;
        public CheckInAttendanceHandler(IMemberServices memberServices, ISubscriptionServices subscriptionServices, IAttendanceServices attendanceServices)
        {
            _memberServices = memberServices;
            _subscriptionServices = subscriptionServices;
            _attendanceServices = attendanceServices;
        }

        public async Task<Response<string>> Handle(CheckInAttendanceCommand request, CancellationToken cancellationToken)
        {
            var member = await _memberServices.GetMemberByIdAsync(request.MemberId);
       
            if (member == null)
            {
                return NotFound<string>("Member Not Found");
            }
            var memberSub = await _subscriptionServices.GetSubscriptionByMemberIdAsync(request.MemberId);
            if (memberSub == null)
            {
                return NotFound<string>("Subscription Not Found");
            }
            if (memberSub.Status != SubscriptionStatus.Active)
            {
                return BadRequest<string>("Member Subscription Is Not Active");
            }
            var LastAttendance =await _attendanceServices.GetLastAttendanceByMemberIdAsync(request.MemberId);
            if (LastAttendance != null && LastAttendance.ChickOut == null)
            {
                return BadRequest<string>("Member Already Checked In");
            }
            var attendance = new Attendance();
            attendance.ChickIn = DateTime.UtcNow;
            attendance.MemberId = request.MemberId;
           var result= await _attendanceServices.CreateAttendanceAsync(attendance);
            if (result != "Success")
            {
                return BadRequest<string>();
            }
            return Success<string>("Check-in Successfully");
        }

        public async Task<Response<string>> Handle(CheckOutAttendanceCommand request, CancellationToken cancellationToken)
        {
            var member = await _memberServices.GetMemberByIdAsync(request.MemberId);

            if (member == null)
            {
                return NotFound<string>("Member Not Found");
            }
            var memberSub = await _subscriptionServices.GetSubscriptionByMemberIdAsync(request.MemberId);
            if (memberSub == null)
            {
                return NotFound<string>("Subscription Not Found");
            }
            if (memberSub.Status != SubscriptionStatus.Active)
            {
                return BadRequest<string>("Member Subscription Is Not Active");
            }
            var LastAttendance = await _attendanceServices.GetLastAttendanceByMemberIdAsync(request.MemberId);
            if (LastAttendance == null || LastAttendance.ChickOut != null)
            {
                return BadRequest<string>("Member Is Not Checked In");
            }

            LastAttendance.ChickOut = DateTime.UtcNow;
            var result = await _attendanceServices.UpdateAttendanceAsync(LastAttendance);
            if (result != "Success")
            {
                return BadRequest<string>();
            }
            return Success<string>("Check-out Successfully");
        }
    }
}
