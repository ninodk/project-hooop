using System;
using System.Net.Http;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Text;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Hooop.Client.Shared;
using Microsoft.AspNetCore.Components.Authorization;
using Hooop.Shared.Artwork;
using Hooop.Shared.Collections;
using Hooop.Shared.Categories;
using Append.Blazor.Sidepanel;
using Hooop.Client.Ordering;
using Hooop.Client.Artwork;
using Hooop.Client.Collections;
using Hooop.Client.Categories;
using Hooop.Shared.Property;
using Hooop.Shared.User;
using Hooop.Services.Users;
using Hooop.Client.Infrastructure;

namespace Hooop.Client
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebAssemblyHostBuilder.CreateDefault(args);
            builder.RootComponents.Add<App>("#app");
            builder.Services.AddAuthorizationCore();
            builder.Services.AddScoped<AuthenticationStateProvider, FakeAuthenticationProvider>();
            
            
            
            builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri(builder.HostEnvironment.BaseAddress) });
            builder.Services.AddSidepanel();
            builder.Services.AddScoped<Cart>();

            builder.Services.AddScoped<IArtworkService, ArtworkService>();
            builder.Services.AddScoped<ICategoryService, CategoryService>();
            builder.Services.AddScoped<ICollectionService, CollectionService>();
            builder.Services.AddScoped<IPropertyService, PropertyService>();
            builder.Services.AddScoped<IUserService, FakeUserService>();
            builder.Services.AddHttpClient<StorageService>();

            //builder.Services.AddScoped<IUserService, UserService>();
            await builder.Build().RunAsync();
        }
    }
}
