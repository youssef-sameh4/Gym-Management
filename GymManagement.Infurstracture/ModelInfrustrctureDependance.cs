using GymManagement.Infrastructure.InfrastructureBases;
using GymManagement.Infrastructure.Interfaces;
using GymManagement.Infrastructure.Repositories;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagement.Infrastructure
{
    public static class ModelInfrustrctureDependance
    {
        public static IServiceCollection AddInfrustrctureDependance(this IServiceCollection services)
        {
            services.AddTransient<IMemberRepository, MemberRepository>();
            services.AddTransient<ISubscriptionRepository, SubscriptionRepository>();
            services.AddTransient<IAttendanceRepository, AttendanceRepository>();
            services.AddTransient<ITrainerRepository, TrainerRepository>();
            services.AddTransient<IAuthRepository, AuthRepository>();
            services.AddTransient(typeof(IGenericRepositoryAsync<>), typeof(GenericRepositoryAsync<>));
            return services;
        }
    }
}
