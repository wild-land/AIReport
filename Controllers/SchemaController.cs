using AIStatement.Api.Models.Api;
using AIStatement.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace AIStatement.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SchemaController : ControllerBase
    {
        private readonly IVectorMemoryService _vectorService;

        public SchemaController(IVectorMemoryService vectorService)
        {
            _vectorService = vectorService;
        }

        [HttpPost("update")]
        public async Task<IActionResult> UpdateSchema([FromBody] SchemaUpdateRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.TableName))
            {
                return BadRequest("Table name is required.");
            }

            await _vectorService.UpdateSchemaAsync(request);
            return Ok(new { message = $"Schema for '{request.TableName}' updated successfully." });
        }
    }
}
