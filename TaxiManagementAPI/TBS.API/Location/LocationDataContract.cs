using Newtonsoft.Json;
using System.ComponentModel.DataAnnotations;

namespace TBS.API
{
    public class LocationRequest
    {
        public string? Street { get; set; }

        [RegularExpression(@"^(([A-za-z]+[\s]{1}[A-za-z]+)|([A-Za-z]+))$", ErrorMessage = "Area Name cannot contain special and numeric character")]
        public string? Area { get; set; }

        [RegularExpression(@"^(([A-za-z]+[\s]{1}[A-za-z]+)|([A-Za-z]+))$", ErrorMessage = "City Name cannot contain special and numeric character")]
        public string? City { get; set; }

        [RegularExpression(@"^(([A-za-z]+[\s]{1}[A-za-z]+)|([A-Za-z]+))$", ErrorMessage = "State Name cannot contain special and numeric character")]
        public string? State { get; set; }
    }

    public class GeoLocationResult
    {
        [JsonProperty("latitude")]
        public double Latitude { get; set; }
        [JsonProperty("longitude")]
        public double Longitude { get; set; }
    }

    public class GeoLocationResponse
    {
        [JsonProperty("data")]
        public GeoLocationResult[]? Results { get; set; }
    }
}
