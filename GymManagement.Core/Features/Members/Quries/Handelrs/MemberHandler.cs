using AutoMapper;
using GymManagement.Core.Bases;
using GymManagement.Core.Features.Members.Quries.DTO;
using GymManagement.Core.Features.Members.Quries.Models;
using GymManagement.Data.Models;
using GymManagement.Services.Interfaces;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagement.Core.Features.Members.Quries.Handelrs
{
    public class MemberHandler : ResponseHandler , IRequestHandler<GetMembers, Response<List<GetAllMembersDTO>>>,
        IRequestHandler<GetMemberById, Response<MemberByIdDTO>>
    {
        private readonly IMemberServices _memberServices;
        private readonly IMapper _mapper;

        public MemberHandler(IMemberServices memberServices, IMapper mapper)
        {
            _memberServices = memberServices;
            _mapper = mapper;
        }

        public async Task<Response<List<GetAllMembersDTO>>> Handle(GetMembers request, CancellationToken cancellationToken)
        {
            var members= await _memberServices.GetMembersAsync();
            var response = _mapper.Map<List<GetAllMembersDTO>>(members);
            return Success(response);
        }

        public async Task<Response<MemberByIdDTO>> Handle(GetMemberById request, CancellationToken cancellationToken)
        {
            var member = await _memberServices.GetMemberByIdAsync(request.id);
            if (member == null)
            {
                return NotFound<MemberByIdDTO>("Member Not Found");
            }
            var response = _mapper.Map<MemberByIdDTO>(member);
            return Success(response);
        }
    }
}
