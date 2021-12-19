using Hooop.Shared.Collections;
using Microsoft.AspNetCore.Components;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Hooop.Client.Collections
{
    public partial class MyCollections
    {
        [Inject] public ICollectionService CollectionService { get; set; }
        private List<CollectionDTO.Index> collections;
        public bool IsRequestingAdd { get; set; } = false;
        protected override async Task OnInitializedAsync()
        {
            CollectionRequest.GetIndex request = new();
            var response = await CollectionService.GetIndexAsync(request);
            collections = response.Collections;
        }
        private void AddButtonPressed()
        {
            IsRequestingAdd = true;
        }
    }
}
