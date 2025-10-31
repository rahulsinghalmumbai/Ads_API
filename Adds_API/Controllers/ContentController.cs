using Adds_API.Entities;
using Adds_API.Services.Data;
using Adds_API.Services.Interface;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Adds_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ContentController : ControllerBase
    {
        private readonly IContent _contentData;
        public ContentController(IContent contentData)
        {
            _contentData= contentData;
        }

        [HttpPost("AddContent")]
        public async Task<IActionResult> AddContent([FromBody] ContentEntity cntEntity)
        {
            try
            {
                var data = await _contentData.AddContent(cntEntity);

                if (data.Status == "Failed" || data.Status == "Error")
                {
                    return BadRequest(data);
                }

                return Ok(data);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, $"Internal Server Error: {ex.Message}");
            }
        }

        [HttpGet("GetContent")]

        public async Task<IActionResult> GetContent(long? id)
        {
            try
            {
                var data = await _contentData.GetContent(id);

                if (data.Status == "Failed" || data.Status == "Error")
                {
                    return BadRequest(data);
                }

                return Ok(data);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, $"Internal Server Error: {ex.Message}");
            }
        }

    }
}
