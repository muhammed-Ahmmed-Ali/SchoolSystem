using Microsoft.Extensions.DependencyInjection;
using School.infrastrcture.Reposatory.ReposatoryImplementation;
using School.infrastrcture.Reposatory.ReposatoryInterfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace School.infrastrcture.ModulareInfrastructureDependencies
{
    public static class InfrastructureDependencies
    {
        public static IServiceCollection InfrastructureDependenciesfun(this IServiceCollection services)
        {
            services.AddTransient<IStudentReposatory,StudentReposatory>();
            services.AddTransient(typeof(IGenericRepository<>), typeof(GenericRepository<>));
            return services;
        }
    }
}
