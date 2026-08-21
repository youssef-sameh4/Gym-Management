using GymManagement.Core.Features.Members.Commends.Models;
using GymManagement.Core.Features.Trainers.Quires.Models;
using GymManagement.Data.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagement.Core.Features.Mapping.Trainers
{
    public partial class TrainersProfile
    {
        public void AddTrainerMapping()
        {
            CreateMap<AddMemberCommends, Trainer>();

        }
    }
}