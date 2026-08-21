using GymManagement.Data.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagement.Services.Interfaces
{
    public interface IAttendanceServices
    {
         Task<string> CreateAttendanceAsync(Attendance attendance);
        Task<Attendance> GetLastAttendanceByMemberIdAsync(int memberId);
        Task<string> UpdateAttendanceAsync(Attendance attendance);
    }
}
