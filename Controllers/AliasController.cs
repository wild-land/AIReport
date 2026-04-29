using AIStatement.Api.Models.Api;
using AIStatement.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace AIStatement.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AliasController : ControllerBase
    {
        private readonly IVectorMemoryService _vectorService;

        public AliasController(IVectorMemoryService vectorService)
        {
            _vectorService = vectorService;
        }

        [HttpPost("update")]
        public async Task<IActionResult> UpdateAlias([FromBody] AliasDtos request)
        {
            if (string.IsNullOrWhiteSpace(request.Name))
            {
                return BadRequest("name is required.");
            }

            await _vectorService.UpdateAliasAsync(request);
            return Ok(new { message = $"alias for '{request.Name}' updated successfully." });
        }
    }
}
