using GymManagement.Data.Models;
using GymManagement.Infrastructure.Context;
using GymManagement.Infrastructure.InfrastructureBases;
using GymManagement.Infrastructure.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagement.Infrastructure.Repositories
{
    public class AttendanceRepository : GenericRepositoryAsync<Attendance>, IAttendanceRepository
    {
        private readonly DbSet<Attendance> _attendance;

        public AttendanceRepository(AppDbContext context) : base(context)
        {
            _attendance = context.Set<Attendance>();
        }
       public async Task<Attendance> GetLastAttendanceByMemberIdAsync(int memberId)
        {
            return await _attendance
                 .Include(m => m.Member)
                 .Where(m => m.MemberId == memberId)
                 .OrderByDescending(m => m.ChickIn)
                 .FirstOrDefaultAsync();
        }

        public async Task<string> UpdateAttendanceAsync(Attendance attendance)
        {
            await UpdateAsync(attendance);
            return "Success";
        }
    }
}
