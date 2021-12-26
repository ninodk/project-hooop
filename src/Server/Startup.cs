using FluentValidation.AspNetCore;
using Hooop.Persistence;
using Hooop.Persistence.Data;
using Hooop.Services;
using Hooop.Shared.Artwork;
using Hooop.Shared.Categories;
using Hooop.Shared.Collections;
using Hooop.Shared.Bid;
using Hooop.Shared.Auction;
using Hooop.Shared.Order;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.OpenApi.Models;
using System;
using Stripe;
using Hooop.Services.Collections;
using Hooop.Services.Categories;
using Hooop.Services.Bid;
using Hooop.Services.Auction;
using Hooop.Services.Order;
using Hooop.Services.Property;
using Hooop.Shared.Property;
using Hooop.Shared.User;
using Hooop.Services.Users;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Hooop.Services.Common;
using MailKit;
using Microsoft.Extensions.Azure;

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
            //stripe globaal
            StripeConfiguration.ApiKey = Configuration["Stripe: SecretKey"];
            // for microsoftsql change UseMySql to UseSQL
            //Blobstorage gaat ook via hier zijn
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
            services.AddControllersWithViews().AddFluentValidation(fv => fv.RegisterValidatorsFromAssemblyContaining<BidDTO.Create.Validator>());
            services.AddControllersWithViews().AddFluentValidation(fv => fv.RegisterValidatorsFromAssemblyContaining<CollectionDTO.Create.Validator>());
            //services.AddControllersWithViews();

            services.AddSwaggerGen(c =>
            {
                c.CustomSchemaIds(x => $"{x.DeclaringType.Name}.{x.Name}");
                c.SwaggerDoc("v1", new OpenApiInfo { Title = "Api", Version = "v1" });
                c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
                {
                    Name = "Authorization",
                    Type = SecuritySchemeType.ApiKey,
                    Scheme = "Bearer",
                    BearerFormat = "JWT",
                    In = ParameterLocation.Header,
                    Description = "JWT Authorization header using the Bearer scheme, make sure to input 'Bearer TOKEN'"

                });
                c.AddSecurityRequirement(new OpenApiSecurityRequirement
                {
                    {
                        new OpenApiSecurityScheme
                        {
                            Reference = new OpenApiReference
                            {
                                Type = ReferenceType.SecurityScheme,
                                Id = "Bearer"
                            }
                        },
                        Array.Empty<string>()
                    }
                });
            });
            services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            }).AddJwtBearer(options =>
            {
                options.Authority = Configuration["Auth0:Authority"];
                options.Audience = Configuration["Auth0:ApiIdentifier"];
            });
            services.AddAuth0AuthenticationClient(config =>
            {
                config.Domain = Configuration["Auth0:Authority"];
                config.ClientId = Configuration["Auth0:ClientId"];
                config.ClientSecret = Configuration["Auth0:ClientSecret"];
            });
            services.AddAuth0ManagementClient().AddManagementAccessToken();

            services.AddRazorPages();
            services.AddScoped<IArtworkService, ArtworkService>();
            services.AddScoped<ICategoryService, CategoryService>();
            services.AddScoped<ICollectionService, CollectionService>();
            services.AddScoped<IPropertyService, PropertyService>();
            services.AddScoped<IStorageService, BlobStorageService>();
            services.AddScoped<IUserService, UserService>();
            services.AddScoped<IBidService, BidService>();
            services.AddScoped<IAuctionService, AuctionService>();
            services.AddScoped<IOrderService, Services.Order.OrderService>();
            //mail
            services.Configure<AppSettings>(Configuration.GetSection("AppSettings"));
            services.AddScoped<IEmailService, EmailService>();

            services.AddScoped<HoopDataInitializer>();
            services.AddCors(options => options.AddPolicy("AllowAllOrigins", builder => builder.AllowAnyOrigin()));
        }


        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env, ArtworkDbContext dbContext, HoopDataInitializer init)
        {

            if (env.IsDevelopment())
            {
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

            init.SeedData();

            app.UseHttpsRedirection();
            app.UseBlazorFrameworkFiles();
            app.UseStaticFiles();

            app.UseRouting();

            app.UseAuthentication();
            app.UseAuthorization();

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapRazorPages();
                endpoints.MapControllers();
                endpoints.MapFallbackToFile("index.html");
            });
        }
    }
}
