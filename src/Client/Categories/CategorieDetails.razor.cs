using Hooop.Shared.Artwork;
using Hooop.Shared.Categories;
using Microsoft.AspNetCore.Components;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Hooop.Client.Categories
{
    public partial class CategorieDetails
    {
        private CategoryDTO.Detail category;
        private List<ArtworkDTO.Index> artworks;
        [Parameter] public int Id { get; set; }
        [Inject] public ICategoryService CategoryService { get; set; }
        [Inject] IArtworkService ArtworkService { get; set; }
        protected override async Task OnParametersSetAsync()
        {
            CategoryRequest.GetDetail request = new() { CategoryId = Id };
            var response = await CategoryService.GetDetailAsync(request);
            category = response.Category;

            var responseArtworks = await ArtworkService.GetIndexByCategoryAsync(Id);
            artworks = responseArtworks.Artworks;
        }
    }
}
