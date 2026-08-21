using GymManagement.Core.Bases;
using GymManagement.Core.Features.Members.Quries.DTO;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagement.Core.Features.Members.Quries.Models
{
   
        public class GetMemberById : IRequest<Response<MemberByIdDTO>>
        {
          public int id { set; get; }
        public GetMemberById(int Id)
        {
            id = Id;
        }

        }
    
}
