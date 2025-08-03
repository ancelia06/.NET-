using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System.IO;
//using Contact_CodeFirst.DBContext;
using Contact_CodeFirst.Services;
using Contact_CodeFirst.Repository;

namespace Contact_CodeFirst
{
    public static class DIContainer
    {
        public static ServiceProvider ConfigureServices()
        {
            var config = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .Build();

            var services = new ServiceCollection();

            services.AddSingleton<IConfiguration>(config);
            services.AddDbContext<AppDbContext>();

            // Repositories
            services.AddScoped<IUserRepository, UserRepository>();
            services.AddScoped<IContactRepository, ContactRepository>();
            services.AddScoped<IContactDetailRepository, ContactDetailRepository>();

            // Services
            services.AddScoped<IUserServices, UserServices>();
            services.AddScoped<IContactService, ContactService>();
            services.AddScoped<IContactDetailService, ContactDetailService>();

            return services.BuildServiceProvider();
        }
    }
}
