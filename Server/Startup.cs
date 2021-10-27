using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.HttpsPolicy;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.ResponseCompression;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System.Linq;
using Hooop.Domain.Repo;
using Hooop.Server.Data;
using Hooop.Server.Data.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Hooop.Server
{
    public class Startup
    {
        public Startup(IConfiguration configuration)
        {
            Configuration = configuration;
        }

        public IConfiguration Configuration { get; }

        // This method gets called by the runtime. Use this method to add services to the container.
        // For more information on how to configure your application, visit https://go.microsoft.com/fwlink/?LinkID=398940
        public void ConfigureServices(IServiceCollection services)
        {

            // services.AddControllersWithViews();  // do i need views for backend?
            // services.AddRazorPages();  // same
            services.AddControllers();
            services.AddDbContext<HooopContext>(options => 
                options.UseSqlServer(Configuration.GetConnectionString("HoopContext")));

            services.AddScoped<HooopDataInitializer>();
            // repo registered
            services.AddScoped<IUserRepository, UserRepository>();
            services.AddScoped<IArtisticObjRepository, ArtisticObjRepository>();
            // Register the Swagger services
            services.AddOpenApiDocument(c =>
            {
                c.DocumentName = "apidocs";
                c.Title = "Hoop API";
                c.Version = "v1";
                c.Description = "The Hoop API documentation description.";
            }); //for OpenAPI 3.0 else AddSwaggerDocument();

            services.AddCors(options => options.AddPolicy("AllowAllOrigins", builder => builder.AllowAnyOrigin()));
        }

        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env, HooopDataInitializer woopDataInitializer)
        {
            if(env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }

            app.UseHttpsRedirection();

            // Register the Swagger generator and the Swagger UI middlewares
            app.UseOpenApi();
            app.UseSwaggerUi3();

            app.UseRouting();

            app.UseAuthorization();

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllers();
            });

            woopDataInitializer.InitializeData(); // can be used for testing/dev purpose, in production might be removed
        }
    }
}
