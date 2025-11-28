using WebApiExam.Models.OpenWeatherMap;
using WebApiExam.Models.OpenWeatherMapXml;

namespace WebApiExam.Services.Interface
{
    public interface IWeatherMapService
    {
        Task<OpenWeatherMap> GetWeatherDataAsync(string city);
        Task<OpenWeatherMapXml> GetWeatherDataXmlAsync(string city);
    }
}
