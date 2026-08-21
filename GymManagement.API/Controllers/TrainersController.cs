using GymManagement.Core.Features.Members.Commends.Models;
using GymManagement.Core.Features.Trainers.Commends.Models;
using GymManagement.Core.Features.Trainers.Quires.Models;
using GymManagement.Data.AppMetaData;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace GymManagement.API.Controllers
{
   
    [ApiController]
    public class TrainersController : ControllerBase
    {
        private readonly IMediator _mediator;

        public TrainersController(IMediator mediator)
        {
            _mediator = mediator;
        }
        [HttpGet(Router.Trainer.List)]

        public async Task<IActionResult> GetAllTrainers()
        {
            var response = await _mediator.Send(new GetAllTrainersQuires());
            return Ok(response);
        }
        [HttpGet(Router.Trainer.GetById)]

        public async Task<IActionResult> GetTrainerById([FromRoute] int Id)
        {
            var response = await _mediator.Send(new GetByIdTrainerQuires(Id));
            return Ok(response);
        }
        [HttpPost(Router.Trainer.Create)]

        public async Task<IActionResult> CreateTrainer([FromBody] AddTrainerCommend trainerCommend)
        {
            var response = await _mediator.Send(trainerCommend);
            return Ok(response);
        }
        [HttpDelete(Router.Trainer.Delete)]

        public async Task<IActionResult> DeleteTrainer([FromRoute] int Id)
        {
            var response = await _mediator.Send(new DeleteTrainerCommend(Id));
            return Ok(response);
        }
        [HttpPut(Router.Trainer.Update)]

        public async Task<IActionResult> UpdateTrainer([FromBody] UpdateTrainerCommend trainerCommend)
        {
            var response = await _mediator.Send(trainerCommend);
            return Ok(response);
        }
    }
}
