using Hooop.Shared.Collections;
using Microsoft.AspNetCore.Components;
using System;
using System.Threading.Tasks;

namespace Hooop.Client.Collections
{
    public partial class CollectionDetails
    {
        private CollectionDTO.Detail collection;
        [Parameter] public int Id { get; set; }
        [Inject] public ICollectionService CollectionService { get; set; }
        protected override async Task OnParametersSetAsync()
        {
            CollectionRequest.GetDetail request = new() { CollectionId = Id };
            var response = await CollectionService.GetDetailAsync(request);
            collection = response.Collection;
            Console.WriteLine(collection.Name);
        }
    }
}
