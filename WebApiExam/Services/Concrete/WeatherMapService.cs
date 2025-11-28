using System.Text.Json;
using System.Text.Json.Serialization;
using System.Xml.Serialization;
using WebApiExam.Models;
using WebApiExam.Services.Interface;
using WebApiExam.Models.OpenWeatherMap;
using WebApiExam.Models.OpenWeatherMapXml;
namespace WebApiExam.Services.Concrete
{
    public class WeatherMapService : IWeatherMapService
    {
        private readonly HttpClient _httpClient;
        private string _apiKey;

        public WeatherMapService(HttpClient httpClient, IConfiguration configuration, ILogger<WeatherMapService> logger)
        {
            _httpClient = httpClient;
            _apiKey = configuration.GetValue<string>("OpenWeatherMap:ApiKey") ?? string.Empty;
        }

        public async Task<OpenWeatherMap> GetWeatherDataAsync(string city)
        {
            var apiUrl = string.Format(@"https://api.openweathermap.org/data/2.5/weather?q={0}&appid={1}", city, _apiKey);
            var response = await _httpClient.GetAsync(apiUrl);
            response.EnsureSuccessStatusCode();

            var content = await response.Content.ReadAsStringAsync();

            var jsonOptions = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true,
            };
            var jsonContent = JsonSerializer.Deserialize<OpenWeatherMap>(content ,jsonOptions) ?? new OpenWeatherMap();

            return jsonContent;
        }

        public async Task<OpenWeatherMapXml> GetWeatherDataXmlAsync(string city)
        {
            var apiUrl = string.Format(@"https://api.openweathermap.org/data/2.5/weather?q={0}&appid={1}&mode=xml", city, _apiKey);
            var response = await _httpClient.GetAsync(apiUrl);
            response.EnsureSuccessStatusCode();

            var contentXml = await response.Content.ReadAsStringAsync();


            var serializer = new XmlSerializer(typeof(OpenWeatherMapXml));
            using var reader = new System.IO.StringReader(contentXml);

            return serializer.Deserialize(reader) as OpenWeatherMapXml ?? new OpenWeatherMapXml();
        }
    }
}
