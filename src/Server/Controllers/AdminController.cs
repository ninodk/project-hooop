using Hooop.Shared.Categories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace Hooop.Server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class AdminController : ControllerBase
    {
        private readonly ICategoryService categoryService;

        public AdminController(ICategoryService categoryService)
        {
            this.categoryService = categoryService;
        }

        [HttpGet]
        public Task<CategoryResponse.GetIndex> GetCategoryIndexAsync([FromQuery] CategoryRequest.GetIndex request)
        {
            return categoryService.GetIndexAsync(request);
        }

        [HttpGet("list")]
        public async Task<CategoryResponse.GetList> GetCategoryListAsync()
        {
            return await categoryService.GetListAsync();
        }

        [HttpGet("{CategoryId}")]
        public Task<CategoryResponse.GetDetail> GetCategoryDetailAsync([FromQuery] CategoryRequest.GetDetail request)
        {
            return categoryService.GetDetailAsync(request);
        }
        [HttpPost]
        public Task<CategoryResponse.Create> CreateCategoryAsync([FromBody] CategoryRequest.Create request)
        {
            return categoryService.CreateAsync(request);
        }
        [HttpPut]
        public Task<CategoryResponse.Edit> EditCategoryAsync([FromBody] CategoryRequest.Edit request)
        {
            return categoryService.EditAsync(request);
        }


    }
}
