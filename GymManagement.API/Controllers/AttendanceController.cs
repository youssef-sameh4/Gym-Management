using GymManagement.Core.Features.Attendances.Commands.CheckIn;
using GymManagement.Core.Features.Attendances.Commands.Model;
using GymManagement.Data.AppMetaData;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace GymManagement.API.Controllers
{
    
    [ApiController]
    public class AttendanceController : ControllerBase
    {
        private readonly IMediator _mediator;

        public AttendanceController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost(Router.Attendance.CheckIn)]
        public async Task<IActionResult> CheckIn(int Id)
        {
            var command = new CheckInAttendanceCommand
            {
                MemberId = Id
            };
            var response = await _mediator.Send(command);
            return Ok(response);
        }
        [HttpPost(Router.Attendance.CheckOut)]
        public async Task<IActionResult> CheckOut(int Id)
        {
           
            var response = await _mediator.Send(new CheckOutAttendanceCommand(Id));
            return Ok(response);
        }
    }
}
