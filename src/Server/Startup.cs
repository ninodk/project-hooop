using FluentValidation.AspNetCore;
using Hooop.Persistence;
using Hooop.Services;
using Hooop.Shared.Artwork;
using Hooop.Shared.Categories;
using Hooop.Shared.Collections;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.OpenApi.Models;
using System;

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
            services.AddDbContext<ArtworkDbContext>(options =>
            {
                options.UseMySql(Configuration.GetConnectionString("HostedDevDBConnection"), MySqlServerVersion.LatestSupportedServerVersion,
                sqlOptions =>
                {
                    sqlOptions.EnableRetryOnFailure(
                    maxRetryCount: 10,
                    maxRetryDelay: TimeSpan.FromSeconds(30),
                    errorNumbersToAdd: null);
                });
                //enkel tijdens developmenttijd onderste 2 gebruiken, anders kan je sensitive data zien
                options.EnableDetailedErrors();
                options.EnableSensitiveDataLogging();
            });

            services.AddControllersWithViews().AddFluentValidation(fv => fv.RegisterValidatorsFromAssemblyContaining<ArtworkDTO.Create.Validator>());
            services.AddSwaggerGen(c =>
            {
                c.CustomSchemaIds(x => $"{x.DeclaringType.Name}.{x.Name}");
                c.SwaggerDoc("v1", new OpenApiInfo { Title = "Api", Version = "v1" });
            });
            services.AddRazorPages();
            services.AddScoped<IArtworkService, ArtworkService>();
            services.AddScoped<ICategoryService, FakeCategoryService>();
            services.AddScoped<ICollectionService, FakeCollectionService>();
            services.AddCors(options => options.AddPolicy("AllowAllOrigins", builder => builder.AllowAnyOrigin()));
        }


        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env, ArtworkDbContext dbContext)
        {

            if (env.IsDevelopment())
            {
                //Dit is het snelste zonder migratie te werken
                //dbContext.Database.EnsureDeleted();
                //dbContext.Database.EnsureCreated();

                app.UseDeveloperExceptionPage();
                app.UseWebAssemblyDebugging();
                app.UseSwagger();
                app.UseSwaggerUI(c =>
                {
                    c.SwaggerEndpoint("/swagger/v1/swagger.json", "the api V1");
                }
                );
            }
            else
            {
                app.UseExceptionHandler("/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseRouting();
            //app.UseAuthorization();
            app.UseBlazorFrameworkFiles();
            app.UseStaticFiles();



            app.UseEndpoints(endpoints =>
            {
                endpoints.MapRazorPages();
                endpoints.MapControllers();
                endpoints.MapFallbackToFile("index.html");
            });
        }
    }
}
