using GymManagement.Infrastructure.Interfaces;
using GymManagement.Infrastructure.Repositories;
using GymManagement.Services.Interfaces;
using GymManagement.Services.Services;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagement.Services
{
    public static class ModelServicesDependance
    {
        public static IServiceCollection AddServiceDependance(this IServiceCollection services)
        {
            services.AddTransient<IMemberServices, MemberServices>();
            services.AddTransient<ISubscriptionServices, SubscriptionServices>();
            services.AddTransient<IAttendanceServices, AttendanceServices>();
            services.AddTransient<ISubscriptionServices, SubscriptionServices>();
            services.AddTransient<ITrainerServices, TrainerServices>();
            services.AddTransient<IJwtService, JwtService>();
            services.AddTransient<IAuthService, AuthService>();
            return services;
        }
    }
}
