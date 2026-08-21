using GymManagement.Core.Features.Mapping.Members;
using GymManagement.Core.Features.Mapping.Subscriptions;
using GymManagement.Services.Interfaces;
using GymManagement.Services.Services;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Reflection.Metadata;
using System.Text;
using System.Threading.Tasks;
namespace GymManagement.Core
{
    public static  class ModelCoreDependance
    {
        public static IServiceCollection AddCoreDependance(this IServiceCollection services)
        {
            services.AddMediatR(cfg =>
         cfg.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly()));

            services.AddAutoMapper(
         cfg => { },
         typeof(MemberProfile).Assembly);

            services.AddAutoMapper(
         cfg => { },
         typeof(SubscriptionProfile).Assembly);

            return services;
        }
    }
}
