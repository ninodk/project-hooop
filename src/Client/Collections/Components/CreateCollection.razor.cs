using Append.Blazor.Sidepanel;
using Hooop.Shared.Collections;
using Microsoft.AspNetCore.Components;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Hooop.Client.Collections.Components
{
    public partial class CreateCollection
    {
        public CollectionDTO.Create collection = new();
        [Inject] public ICollectionService CollectionService { get; set; }
        [Inject] public NavigationManager NavigationManager { get; set; }
        [Inject] public ISidepanelService Sidepanel { get; set; }

        private async Task CreateCollectionAsync()
        {
            CollectionRequest.Create request = new()
            {
                Collection = collection
            };
            var response = await CollectionService.CreateAsync(request);
            Sidepanel.Close();
        }
    }
}
