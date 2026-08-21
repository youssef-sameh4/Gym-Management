using GymManagement.Core.Bases;
using GymManagement.Core.Features.Members.Quries.DTO;
using GymManagement.Data.Models;
using MediatR;
using Microsoft.VisualStudio.TestPlatform.ObjectModel.Client;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagement.Core.Features.Members.Quries.Models
{
    public class GetMembers : IRequest<Response<List<GetAllMembersDTO>>>
    {

    }
}
