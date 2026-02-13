using Microsoft.Extensions.DependencyInjection;
using School.Core.ServiceInterfaces;
using School.Service.ServiceImplementition;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace School.Service.ModularServiceDependencies
{
    public static class ServiceDependencies
    {
        public static IServiceCollection ServiceDependenciesfun(this IServiceCollection services)
        {
            services.AddTransient<IStudentService, StudentService>();
            return services;
        }
    }
}
