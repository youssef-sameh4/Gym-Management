using AutoMapper;

using GymManagement.Core.Features.Members.Quries.DTO;
using GymManagement.Data.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace GymManagement.Core.Features.Mapping.Members
{
    public partial class MemberProfile:Profile
    {
        public MemberProfile()
        {
            GetMemberListMapping();
            GetMemberByIdMapping();
            AddMemberMapping();
            UpdateMemberMapping();
        }
    }
}
