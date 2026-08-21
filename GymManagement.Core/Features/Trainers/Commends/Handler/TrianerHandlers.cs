using AutoMapper;
using GymManagement.Core.Bases;
using GymManagement.Core.Features.Trainers.Commends.Models;
using GymManagement.Data.Models;
using GymManagement.Services.Interfaces;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagement.Core.Features.Trainers.Commends.Handler
{
    public class TrianerHandlers : ResponseHandler,
        IRequestHandler<AddTrainerCommend,Response< string>>,
        IRequestHandler<DeleteTrainerCommend, Response< string>>,
        IRequestHandler<UpdateTrainerCommend, Response< string>>
    {
        private readonly ITrainerServices _trainerServices;
        private readonly IMapper _mapper;

        public TrianerHandlers(ITrainerServices trainerServices, IMapper mapper)
        {
            _trainerServices = trainerServices;
            _mapper = mapper;
        }

        public async Task<Response<string>> Handle(AddTrainerCommend request, CancellationToken cancellationToken)
        {
            var trainer = _mapper.Map<Trainer>(request);
            var result = await _trainerServices.CreateTrainerAsync(trainer);
            if (result == "Seccess")
            {
                return Created("Member Added Seccessfuly");
            }
            else
            {
                return BadRequest<string>();

            }
        }

        public async Task<Response<string>> Handle(DeleteTrainerCommend request, CancellationToken cancellationToken)
        {
            var result = await _trainerServices.DeletTrainerAsync(request.Id);
            if (result == "Not Found")
            {
                return NotFound<string>("Trainer Not Found");
            }
            else if (result == "Seccess")
            {
                return Deleted<string>();
            }
            else
            {
                return BadRequest<string>();

            }
        }

        public async Task<Response<string>> Handle(UpdateTrainerCommend request, CancellationToken cancellationToken)
        {
            var trainer = _mapper.Map<Trainer>(request);
            var result = await _trainerServices.UpdateTrainerAsync(trainer);
            if (result == "Not Found")
            {
                return NotFound<string>("Trainer Not Found");
            }
            else if (result == "Seccess")
            {
                return Success("Trainer Updated Successfully");
            }
            else
            {
                return BadRequest<string>();

            }
        }
    }
}
