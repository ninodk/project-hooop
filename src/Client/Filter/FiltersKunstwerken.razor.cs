using System.Collections.Generic;
using System.Threading.Tasks;
using Hooop.Shared.Categories;
using Hooop.Shared.Collections;
using Microsoft.AspNetCore.Components;

namespace Hooop.Client.Filter
{
    public partial class FiltersKunstwerken
    {
        [Parameter] public KunstwerkFilter Filter { get; set; }

        private List<CollectionDTO.Index> collections;
        private List<CategoryDTO.Index> categories;
        protected override async Task OnInitializedAsync()
        {
            CollectionRequest.GetIndex request = new();
            var response = await CollectionService.GetIndexAsync(request);
            collections = response.Collections;
            
            CategoryRequest.GetIndex requestCat = new();
            var responseCat = await CategoryService.GetIndexAsync(requestCat);
            categories = responseCat.Categories;
        }
    }

}
