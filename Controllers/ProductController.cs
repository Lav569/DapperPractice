using DbPractice.Models;
using DbPractice.Services;
using Microsoft.AspNetCore.Mvc;

namespace DbPractice.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductController : ControllerBase
    {
        private readonly ProductService _service;

        public ProductController(ProductService service)
        {
            _service = service;
        }

        [HttpPost("bulk-insert")]
        public async Task<IActionResult> BulkInsert(IEnumerable<ProductDto> dtos)
        {
            await _service.BulkInsertAsync(dtos);
            return Ok($"rows inserted");
        }

        [HttpPut("bulk-update")]
        public async Task<IActionResult> BulkUpdate(IEnumerable<ProductDto> dtos)
        {
            await _service.UpdateBulkAsync(dtos);
            return Ok("Bulk Updated");
        }

        [HttpPut("bulk-update-specific")]
        public async Task<IActionResult> BulkUpdateSpecificColumns(IEnumerable<ProductDto> dtos, [FromQuery] string[] columns)
        {
            await _service.UpdateBulkAsync(dtos, columns);
            return Ok("Bulk Updated Specific Columns");
        }
    }
}
