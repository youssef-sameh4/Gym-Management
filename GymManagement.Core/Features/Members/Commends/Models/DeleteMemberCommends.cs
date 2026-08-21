using GymManagement.Core.Bases;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagement.Core.Features.Members.Commends.Models
{
    public class DeleteMemberCommends:IRequest< Response<string>>
    {
        public int Id { set; get; }

        public DeleteMemberCommends(int id)
        {
            Id = id;
        }
    }
}
