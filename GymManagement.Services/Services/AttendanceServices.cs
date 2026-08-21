using GymManagement.Data.Models;
using GymManagement.Infrastructure.Interfaces;
using GymManagement.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagement.Services.Services
{
    public class AttendanceServices : IAttendanceServices
    {
        private readonly IAttendanceRepository _attendanceRepository;

        public AttendanceServices(IAttendanceRepository attendanceRepository)
        {
            _attendanceRepository = attendanceRepository;
        }

        public async Task<string> CreateAttendanceAsync(Attendance attendance)
        {
            await _attendanceRepository.AddAsync(attendance);
            return "Success";
        }

        public async Task<Attendance> GetLastAttendanceByMemberIdAsync(int memberId)
        {
            return await _attendanceRepository.GetLastAttendanceByMemberIdAsync( memberId);
        }

        public async Task<string> UpdateAttendanceAsync(Attendance attendance)
        {
            return await _attendanceRepository.UpdateAttendanceAsync(attendance);
        }
    }
}
