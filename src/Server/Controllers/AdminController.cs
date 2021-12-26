using Hooop.Shared.Categories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace Hooop.Server.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AdminController : ControllerBase
    {
        private readonly ICategoryService categoryService;

        public AdminController(ICategoryService categoryService)
        {
            this.categoryService = categoryService;
        }

        [HttpGet]
        public async Task<CategoryResponse.GetIndex> GetCategoryIndexAsync([FromQuery] CategoryRequest.GetIndex request)
        {
            return await categoryService.GetIndexAsync(request);
        }

        [HttpGet("list")]
        public async Task<CategoryResponse.GetList> GetCategoryListAsync()
        {
            return await categoryService.GetListAsync();
        }

        [HttpGet("{CategoryId}")]
        public Task<CategoryResponse.GetDetail> GetCategoryDetailAsync([FromRoute] CategoryRequest.GetDetail request)
        {
            return categoryService.GetDetailAsync(request);
        }
        [HttpPost]
        [Authorize(Roles = "Administrator")]
        public Task<CategoryResponse.Create> CreateCategoryAsync([FromBody] CategoryRequest.Create request)
        {
            return categoryService.CreateAsync(request);
        }
        [HttpPut]
        [Authorize(Roles = "Administrator")]
        public Task<CategoryResponse.Edit> EditCategoryAsync([FromBody] CategoryRequest.Edit request)
        {
            return categoryService.EditAsync(request);
        }


    }
}
