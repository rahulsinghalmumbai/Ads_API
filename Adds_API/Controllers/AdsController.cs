using Adds_API.Entities;
using Adds_API.Services.Data;
using Adds_API.Services.Interface;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Adds_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AdsController : ControllerBase
    {

        private readonly IAdsData _adsData;
        public AdsController(IAdsData adsData)
        {
            _adsData = adsData;
        }
        [HttpPost("AddAdsData")]
        public async Task<IActionResult> AddContent([FromBody] AdsEntity adsEntity)
        {
            try
            {
                var data = await _adsData.AddAdsData(adsEntity);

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

        [HttpGet("GetAdsData")]
        public async Task<IActionResult> GetAdsData(long? id)
        {
            try
            {
                var result = await _adsData.GetAdsData(id);
                if (result.Status == "Error" || result.Status == "Failed")
                    return BadRequest(result);

                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, $"Internal Server Error: {ex.Message}");
            }

        }
    }
}
