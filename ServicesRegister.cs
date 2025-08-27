//using OnDemandTest.Services;
using OnDemandTest.Services;
using System.Runtime.Versioning;
namespace OnDemandTest
{
    public static class ServiceRegister
    {
        public static void AddService(this IServiceCollection services)
        {
            services.AddScoped<EmployeeService>();
        }
    }
}
