using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using WebApiExam.Services.Concrete;
using WebApiExam.Models.OpenWeatherMap;
using WebApiExam.Models.OpenWeatherMapXml;
using WebApiExam.Services.Interface;

namespace WebApiExam.Controllers
{
    [ApiVersion("1.0")]
    [Route("api/v{version:ApiVersion}/[controller]")]
    [ApiController]
    public class OpenWeatherMapController : ControllerBase
    {
        private readonly IWeatherMapService _weatherMapService;
        private readonly ILogger <OpenWeatherMapController> _logger;

        public OpenWeatherMapController(IWeatherMapService weatherMapService , ILogger<OpenWeatherMapController> logger)
        {
            _weatherMapService = weatherMapService;
            _logger = logger;
        }

        [HttpGet ("GetWeather/{city}")]
        [EndpointDescription ("Access Open Weather Map endpoint to check the weather to supplied city")] 
        [MapToApiVersion("1.0")]
        public async Task<ActionResult<OpenWeatherMap>> GetWeather(string city)
        {
            try
            {
                _logger.LogInformation("Accessing weather on {0}", city);

                OpenWeatherMap weatherMap = await _weatherMapService.GetWeatherDataAsync(city);

                if (weatherMap == null)
                {
                    _logger.LogError("Weather returned null");
                    return StatusCode((int)System.Net.HttpStatusCode.NoContent , "Null response");
                }
                return Ok(weatherMap);
            }
            catch(HttpRequestException httpEx)
            {
                _logger.LogError("HTTP Error : {0}", httpEx.Message);
                return StatusCode((int)System.Net.HttpStatusCode.ServiceUnavailable , "Service Unavailable");
            }
            catch (Exception ex)
            {
                _logger.LogError("Error : {0}", ex.Message);
                return BadRequest(ex.Message);
            }
        }

        [Produces("application/xml")]
        [HttpGet("GetWeatherXml/{city}")]
        [EndpointDescription("Access Open Weather Map endpoint to check the weather to supplied city and response with xml")]
        [MapToApiVersion("1.0")]
        public async Task<ActionResult<OpenWeatherMapXml>> GetWeatherXml(string city)
        {
            try
            {
                _logger.LogInformation("Accessing weather on {0}", city);

                OpenWeatherMapXml weatherMap = await _weatherMapService.GetWeatherDataXmlAsync(city);

                if (weatherMap == null)
                {
                    _logger.LogError("Weather returned null");
                    return StatusCode((int)System.Net.HttpStatusCode.NoContent, "Null response");
                }
                return Ok(weatherMap);
            }
            catch (HttpRequestException httpEx)
            {
                _logger.LogError("HTTP Error : {0}", httpEx.Message);
                return StatusCode((int)System.Net.HttpStatusCode.ServiceUnavailable, "Service Unavailable");
            }
            catch (Exception ex)
            {
                _logger.LogError("Error : {0}", ex.Message);
                return BadRequest(ex.Message);
            }
        }
    }
}
