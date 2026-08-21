using AutoMapper;
using GymManagement.Core.Bases;
using GymManagement.Core.Features.Trainers.Quires.DTO;
using GymManagement.Core.Features.Trainers.Quires.Models;
using GymManagement.Services.Interfaces;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagement.Core.Features.Trainers.Quires.Handlers
{
    public class TrainerHandlers : ResponseHandler,
        IRequestHandler<GetAllTrainersQuires, Response<List<GetAllTrainersDTO>>>,
        IRequestHandler<GetByIdTrainerQuires, Response<GetTrainerByIdDTO>>
    {
        private readonly ITrainerServices _trainerServices;
        private readonly IMapper _mapper;

        public TrainerHandlers(ITrainerServices trainerServices, IMapper mapper)
        {
            _trainerServices = trainerServices;
            _mapper = mapper;
        }

        public async Task<Response<List<GetAllTrainersDTO>>> Handle(GetAllTrainersQuires request, CancellationToken cancellationToken)
        {
            var trainers = await _trainerServices.GetAllTrainerAsync();
            if (trainers == null)
            {
                return NotFound<List<GetAllTrainersDTO>>("trainers Empty");
            }
            var trainersMap = _mapper.Map<List<GetAllTrainersDTO>>(trainers);
            return Success(trainersMap);
        }

        public async Task<Response<GetTrainerByIdDTO>> Handle(GetByIdTrainerQuires request, CancellationToken cancellationToken)
        {
            var trainer = await _trainerServices.GetTrainerByIdAsync(request.Id);
            if (trainer == null)
            {
                return NotFound<GetTrainerByIdDTO>("trainer Not Found");
            }
            var trainersMap = _mapper.Map<GetTrainerByIdDTO>(trainer);
            return Success(trainersMap);
        }
    }
}
