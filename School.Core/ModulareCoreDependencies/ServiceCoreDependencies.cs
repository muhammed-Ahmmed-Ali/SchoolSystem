using MediatR;
using Microsoft.Extensions.DependencyInjection;
using School.Core.Mapping;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
namespace School.Core.ModulareCoreDependencies
{
    public static class ServiceCoreDependencies
    {
        public static IServiceCollection CoreDependenciesfun(this IServiceCollection services)
        {
            services.AddMediatR(cfg =>
             cfg.RegisterServicesFromAssemblies(Assembly.GetExecutingAssembly()));
            services.AddAutoMapper(cfg =>
            {
                cfg.AddProfile<MappingProfile>();
              
            });

            return services;
        }
    }
}
