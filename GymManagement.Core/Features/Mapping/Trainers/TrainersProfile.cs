using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagement.Core.Features.Mapping.Trainers
{
    public partial class TrainersProfile:Profile
    {
        public TrainersProfile()
        {
            GetByIdTrainerMapping();
            GetAllTrainersMapping();
            UpdateTrainerMapping();
            AddTrainerMapping();
        }
    }
}
