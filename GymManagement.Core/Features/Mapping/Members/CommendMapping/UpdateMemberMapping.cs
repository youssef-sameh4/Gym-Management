using GymManagement.Core.Features.Members.Commends.Models;
using GymManagement.Data.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagement.Core.Features.Mapping.Members
{
    public partial class MemberProfile
    {
        public void UpdateMemberMapping()
        {
            CreateMap<UpdateMemberCommends, Member>();

        }
    }
}
