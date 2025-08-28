using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using System.Net.Http.Headers;
using TBS.API;
using TBS.DAL;

namespace TBS.Logic
{
    public class LocationService : ILocationService
    {
        private readonly HttpClient _httpClient;
        private const string ApiEndpoint = "http://api.positionstack.com/v1/forward?access_key=235b16229b92f0f2b41fdfefba929015";
        public LocationService(IUnitOfWork unitOfWork, IConfiguration config)
        {
            _httpClient = new HttpClient();
            _httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
        }

        public async Task<(double Latitude, double Longitude)> GetLatLngAsync(string address)
        {
            var queryParams = $"query={Uri.EscapeDataString(address)}";
            var url = $"{ApiEndpoint}&{queryParams}";

            var response = await _httpClient.GetAsync(url);
            var responseContent = await response.Content.ReadAsStringAsync();

            var responseObject = JsonConvert.DeserializeObject<GeoLocationResponse>(responseContent);

            var location = responseObject.Results[0];
            var latitude = location.Latitude;
            var longitude = location.Longitude;

            return (latitude, longitude);
        }
    }
}