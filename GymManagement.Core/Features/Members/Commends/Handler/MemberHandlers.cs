using AutoMapper;
using GymManagement.Core.Bases;
using GymManagement.Core.Features.Members.Commends.Models;
using GymManagement.Data.Models;
using GymManagement.Services.Interfaces;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace GymManagement.Core.Features.Members.Commends.Handler
{
    public class MemberHandlers : ResponseHandler, 
        IRequestHandler<AddMemberCommends, Response<string>>, 
        IRequestHandler<DeleteMemberCommends, Response<string>>,
         IRequestHandler<UpdateMemberCommends, Response<string>>
    {
        private readonly IMemberServices _memberServices;
        private readonly IMapper _mapper;

        public MemberHandlers(IMemberServices memberServices, IMapper mapper)
        {
            _memberServices = memberServices;
            _mapper = mapper;
        }

        public async Task<Response<string>> Handle(AddMemberCommends request, CancellationToken cancellationToken)
        {
            var member = _mapper.Map<Member>(request);
            var result = await _memberServices.CreateMemberAsync(member);
            
            if(result== "Seccess")
            {
                return Created("Member Added Seccessfuly");
            }
            else
            {
                return BadRequest<string>();

            }
        }

        public async Task<Response<string>> Handle(DeleteMemberCommends request, CancellationToken cancellationToken)
        {
            var result = await _memberServices.DeletMemberAsync(request.Id);
            if (result == "Not Found")
            {
                return NotFound<string>("Member Not Found");
            }
            else if (result == "Seccess")
            {
                return Deleted<string>();
            }
            else
                return BadRequest<string>();

        }

        public async Task<Response<string>> Handle(UpdateMemberCommends request, CancellationToken cancellationToken)
        {
            var newmember = _mapper.Map<Member>(request);
            var result = await _memberServices.UpdateMemberAsync(newmember);
            if (result == "Not Found")
            {
                return NotFound<string>("Member Not Found");
            }
            else if (result == "Seccess")
            {
                return Success<string>("Member Update Seccessfuly");
            }
            else
                return BadRequest<string>();
        }
    }
}
