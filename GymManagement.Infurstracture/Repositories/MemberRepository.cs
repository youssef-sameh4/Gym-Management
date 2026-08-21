using GymManagement.Data.Models;
using GymManagement.Infrastructure.Context;
using GymManagement.Infrastructure.InfrastructureBases;
using GymManagement.Infrastructure.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagement.Infrastructure.Repositories
{
    public class MemberRepository : GenericRepositoryAsync<Member>, IMemberRepository
    {
        private readonly DbSet<Member>_member;

        public MemberRepository(AppDbContext context):base(context)
        {
            _member = context.Set<Member>();
        }

        

        public async Task<List<Member>> GetMembers()
        {
            return await _member.ToListAsync();
        }

       
    }
}
