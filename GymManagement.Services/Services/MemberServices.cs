using GymManagement.Data.Models;
using GymManagement.Infrastructure.Interfaces;
using GymManagement.Infrastructure.Repositories;
using GymManagement.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagement.Services.Services
{
    public class MemberServices : IMemberServices
    {
        private readonly IMemberRepository _memberRepository;

        public MemberServices(IMemberRepository memberRepository)
        {
            _memberRepository = memberRepository;
        }

        public async Task<string> CreateMemberAsync(Member member)
        {
           
            await _memberRepository.AddAsync(member);
            return "Seccess";
        }

        public async Task<string> DeletMemberAsync(int Id)
        {
            var memberDb = await _memberRepository.GetByIdAsync(Id);
            if (memberDb == null)
            {
                return "Not Found";
            }
            await _memberRepository.DeleteAsync(memberDb);
            return "Seccess";
        }

        public async Task<Member> GetMemberByIdAsync(int Id)
        {
            var member = await _memberRepository.GetByIdAsync(Id);
            return member;
        }

       

        public async Task<List<Member>> GetMembersAsync()
        {
            return await _memberRepository.GetMembers();
        }

        public async Task<string> UpdateMemberAsync(Member member)
        {
            var memberDb = await _memberRepository.GetByIdAsync(member.Id);
            if (memberDb == null)
            {
                return "Not Found";
            }
            memberDb.FullName = member.FullName;
            memberDb.Email = member.Email;
            memberDb.Address = member.Address;
            memberDb.PhoneNumber = member.PhoneNumber;
            memberDb.JoinDate = member.JoinDate;
            await _memberRepository.UpdateAsync(memberDb);
            return "Seccess";
        }
        
    }
}
