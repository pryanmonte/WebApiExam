using System.Xml.Serialization;
using WebApiExam.Models.OpenWeatherMap;

namespace WebApiExam.Models.OpenWeatherMapXml
{
    [System.Xml.Serialization.XmlRoot("current")]
    public class OpenWeatherMapXml
    {
        [XmlElement("city")] public CityXml City { get; set; }
        [XmlElement("temperature")] public TemperatureXml Temperature { get; set; }
        [XmlElement("feels_like")] public FeelsLikeXml FeelsLike { get; set; }
        [XmlElement("humidity")] public HumidityXml Humidity { get; set; }
        [XmlElement("pressure")] public PressureXml Pressure { get; set; }
        [XmlElement("wind")] public WindXml Wind { get; set; }
        [XmlElement("clouds")] public CloudsXml Clouds { get; set; }
        [XmlElement("visibility")] public VisibilityXml Visibility { get; set; }
        [XmlElement("precipitation")] public PrecipitationXml Precipitation { get; set; }
        [XmlElement("weather")] public WeatherDetailXml Weather { get; set; }
        [XmlElement("lastupdate")] public LastUpdateXml LastUpdate { get; set; }
    }

    public class CityXml
    {
        [XmlAttribute("id")] public int Id { get; set; }
        [XmlAttribute("name")] public string Name { get; set; }


        [XmlElement("coord")] public CoordXml Coord { get; set; }
        [XmlElement("country")] public string Country { get; set; }
        [XmlElement("timezone")] public int Timezone { get; set; }
        [XmlElement("sun")] public SunXml Sun { get; set; }
    }
    public class CoordXml
    {
        [XmlAttribute("lon")] public float Lon { get; set; }
        [XmlAttribute("lat")] public float Lat { get; set; }
    }
    public class SunXml
    {
        [XmlAttribute("rise")] public string Rise { get; set; }
        [XmlAttribute("set")] public string Set { get; set; }
    }
    public class TemperatureXml
    {
        [XmlAttribute("value")] public float Value { get; set; }
        [XmlAttribute("min")] public float Min { get; set; }
        [XmlAttribute("max")] public float Max { get; set; }
        [XmlAttribute("unit")] public string Unit { get; set; }
    }
    public class FeelsLikeXml
    {
        [XmlAttribute("value")] public float Value { get; set; }
        [XmlAttribute("unit")] public string Unit { get; set; }
    }
    public class HumidityXml
    {
        [XmlAttribute("value")] public float Value { get; set; }
        [XmlAttribute("unit")] public string Unit { get; set; }
    }
    public class PressureXml
    {
        [XmlAttribute("value")] public float Value { get; set; }
        [XmlAttribute("unit")] public string Unit { get; set; }
    }
    public class WindXml
    {
        [XmlElement("speed")] public WindSpeedXml Speed { get; set; }
        [XmlElement("direction")] public WindDirectionXml Direction { get; set; }
    }
    public class WindSpeedXml
    {
        [XmlAttribute("value")] public float Value { get; set; }
        [XmlAttribute("unit")] public string Unit { get; set; }
        [XmlAttribute("name")] public string Name { get; set; }
    }
    public class WindDirectionXml
    {
        [XmlAttribute("value")] public int Value { get; set; }
        [XmlAttribute("code")] public string Code { get; set; }
        [XmlAttribute("name")] public string Name { get; set; }
    }
    public class CloudsXml
    {
        [XmlAttribute("value")] public int Value { get; set; }
        [XmlAttribute("name")] public string Name { get; set; }
    }
    public class VisibilityXml
    {
        [XmlAttribute("value")] public int Value { get; set; }
    }
    public class PrecipitationXml
    {
        [XmlAttribute("mode")] public string Mode { get; set; }
    }
    public class WeatherDetailXml
    {
        [XmlAttribute("number")] public int Number { get; set; }
        [XmlAttribute("value")] public string Value { get; set; }
        [XmlAttribute("icon")] public string Icon { get; set; }
    }
    public class LastUpdateXml
    {
        [XmlAttribute("value")] public string Value { get; set; }
    }

}
