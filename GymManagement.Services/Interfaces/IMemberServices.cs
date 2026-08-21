using GymManagement.Data.Models;
using GymManagement.Infrastructure.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagement.Services.Interfaces
{
    public interface IMemberServices
    {
        Task<List<Member>> GetMembersAsync();
        Task<Member> GetMemberByIdAsync(int Id);
        Task<string> CreateMemberAsync(Member member);
        Task<string> UpdateMemberAsync(Member member);
        Task<string> DeletMemberAsync(int Id);
    }
}
