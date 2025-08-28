using Microsoft.EntityFrameworkCore;
using System.Text.Json.Serialization;
using TBS.DAL;

namespace TaxiManagementAPI
{
    public class Startup
    {
        IConfiguration configuration { get; }

        public Startup(IConfiguration configuration)
        {
            this.configuration = configuration;
        }

        public void ConfigureServices(IServiceCollection services)
        {
            services.AddDbContext<TaxiDbContext>(op => op.UseSqlServer(configuration.GetConnectionString("Database")));

            services.AddControllers().AddJsonOptions(x =>
                x.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles);
        }

        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            app.UseRouting();
            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllers();
            });
        }
    }
}