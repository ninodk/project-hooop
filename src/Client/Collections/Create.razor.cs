using Hooop.Shared.Collections;
using Microsoft.AspNetCore.Components;
using System.Threading.Tasks;

namespace Hooop.Client.Collections
{
    public partial class Create
    {
        public CollectionDTO.Create collection = new();
        [Inject] public ICollectionService CollectionService { get; set; }
        [Inject] public NavigationManager NavigationManager { get; set; }
        
        private async Task CreateCollectionAsync()
        {
            CollectionRequest.Create request = new()
            {
                Collection = collection
            };
            var response = await CollectionService.CreateAsync(request);
            NavigationManager.NavigateTo($"collections");
            
        }
    }
}
