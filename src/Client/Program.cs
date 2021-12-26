using Append.Blazor.Sidepanel;
using Hooop.Client.Artwork;
using Hooop.Client.Auction;
using Hooop.Client.Bid;
using Hooop.Client.Categories;
using Hooop.Client.Collections;
using Hooop.Client.Infrastructure;
using Hooop.Client.Ordering;
using Hooop.Client.Users;
//using Hooop.Services.Users;
using Hooop.Shared.Artwork;
using Hooop.Shared.Auction;
using Hooop.Shared.Bid;
using Hooop.Shared.Categories;
using Hooop.Shared.Collections;
using Hooop.Shared.Order;
using Hooop.Shared.Property;
using Hooop.Shared.User;
using Microsoft.AspNetCore.Components.WebAssembly.Authentication;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;


namespace Hooop.Client
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebAssemblyHostBuilder.CreateDefault(args);
            builder.RootComponents.Add<App>("#app");

            builder.Services.AddHttpClient("AuthenticatedServerAPI", client => {
                    client.BaseAddress = new Uri(builder.HostEnvironment.BaseAddress);
                    client.DefaultRequestVersion = HttpVersion.Version30;
                    client.DefaultVersionPolicy = HttpVersionPolicy.RequestVersionExact;
                })
                .AddHttpMessageHandler<BaseAddressAuthorizationMessageHandler>();

            builder.Services.AddScoped(sp => sp.GetRequiredService<IHttpClientFactory>()
                   .CreateClient("AuthenticatedServerAPI"));

            builder.Services.AddHttpClient<PublicClient>(client => client.BaseAddress = new Uri(builder.HostEnvironment.BaseAddress));
            builder.Services.AddOidcAuthentication(options =>
            {
                builder.Configuration.Bind("Auth0", options.ProviderOptions);
                options.ProviderOptions.ResponseType = "code";
                options.ProviderOptions.AdditionalProviderParameters.Add("audience", builder.Configuration["Auth0:Audience"]);
            }).AddAccountClaimsPrincipalFactory<ArrayClaimsPrincipalFactory<RemoteUserAccount>>();

            builder.Services.AddSidepanel();
            builder.Services.AddScoped<Cart>();

            builder.Services.AddScoped<IArtworkService, ArtworkService>();
            builder.Services.AddScoped<ICategoryService, CategoryService>();
            builder.Services.AddScoped<ICollectionService, CollectionService>();
            builder.Services.AddScoped<IPropertyService, PropertyService>();
            builder.Services.AddScoped<IUserService, UserService>();
            builder.Services.AddHttpClient<StorageService>();
            builder.Services.AddScoped<IBidService, BidService>();
            builder.Services.AddScoped<IAuctionService, AuctionService>();
            builder.Services.AddScoped<IOrderService, OrderService>();

            await builder.Build().RunAsync();
        }
    }
}
