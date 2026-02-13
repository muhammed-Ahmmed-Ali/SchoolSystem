
using Microsoft.EntityFrameworkCore;
using School.Core.ModulareCoreDependencies;
using School.infrastrcture.Context;
using School.infrastrcture.ModulareInfrastructureDependencies;
using School.Service.ModularServiceDependencies;

namespace School.Api
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddDbContext<ApplicationDBContext>(options =>
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"))
            );
            builder.Services.InfrastructureDependenciesfun()
                             .CoreDependenciesfun()
                             .ServiceDependenciesfun();
            builder.Services.AddHttpContextAccessor();



            builder.Services.AddControllers();
           


            var app = builder.Build();

           

            app.UseHttpsRedirection();

            app.UseAuthorization();

            app.MapControllers();

            app.Run();
        }
    }
}
