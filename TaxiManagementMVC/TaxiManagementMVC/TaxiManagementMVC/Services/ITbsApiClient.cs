using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Net;

namespace TaxiManagementMVC.Services
{
    public interface ITbsApiClient
    {
        Task<T?> GetAsync<T>(string url);
        Task<T?> PostAsync<T>(string url, object? payload = null);
        Task<T?> PutAsync<T>(string url, object? payload = null);
        Task<bool> DeleteAsync(string url);
    }

    /// <summary>
    /// Minimal wrapper around the API HttpClient to keep token management,
    /// serialization, and error handling in one place for the MVC layer.
    /// </summary>
    public class TbsApiClient : ITbsApiClient
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ILogger<TbsApiClient> _logger;

        public TbsApiClient(
            IHttpClientFactory httpClientFactory,
            IHttpContextAccessor httpContextAccessor,
            ILogger<TbsApiClient> logger)
        {
            _httpClientFactory = httpClientFactory;
            _httpContextAccessor = httpContextAccessor;
            _logger = logger;
        }

        public async Task<T?> GetAsync<T>(string url)
        {
            using var client = CreateClient();
            var response = await client.GetAsync(url);
            return await ReadResponse<T>(response, url);
        }

        public async Task<T?> PostAsync<T>(string url, object? payload = null)
        {
            using var client = CreateClient();
            HttpResponseMessage response;

            if (payload == null)
            {
                response = await client.PostAsync(url, null);
            }
            else
            {
                response = await client.PostAsJsonAsync(url, payload);
            }

            return await ReadResponse<T>(response, url);
        }

        public async Task<T?> PutAsync<T>(string url, object? payload = null)
        {
            using var client = CreateClient();
            HttpResponseMessage response;

            if (payload == null)
            {
                response = await client.PutAsync(url, null);
            }
            else
            {
                response = await client.PutAsJsonAsync(url, payload);
            }

            return await ReadResponse<T>(response, url);
        }

        public async Task<bool> DeleteAsync(string url)
        {
            using var client = CreateClient();
            var response = await client.DeleteAsync(url);

            if (!response.IsSuccessStatusCode)
            {
                await LogFailure(response, url);
                return false;
            }

            return true;
        }

        private HttpClient CreateClient()
        {
            var client = _httpClientFactory.CreateClient("APIClient");
            client.DefaultRequestHeaders.Authorization = null;

            var token = _httpContextAccessor.HttpContext?.Session.GetString("Token");
            if (!string.IsNullOrWhiteSpace(token))
            {
                client.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", token);
            }

            return client;
        }

        private async Task<T?> ReadResponse<T>(HttpResponseMessage response, string url)
        {
            if (response.StatusCode == HttpStatusCode.Unauthorized)
            {
                _logger.LogWarning("Unauthorized response from {Url}", url);
                return default;
            }

            if (!response.IsSuccessStatusCode)
            {
                await LogFailure(response, url);
                return default;
            }

            try
            {
                return await response.Content.ReadFromJsonAsync<T>();
            }
            catch (Exception ex)
            {
                var body = await response.Content.ReadAsStringAsync();
                _logger.LogError(ex, "Failed to deserialize response from {Url}. Body: {Body}", url, body);
                return default;
            }
        }

        private async Task LogFailure(HttpResponseMessage response, string url)
        {
            var body = response.Content != null ? await response.Content.ReadAsStringAsync() : string.Empty;
            _logger.LogWarning("API call to {Url} failed with {StatusCode}. Body: {Body}", url, response.StatusCode, body);
        }
    }
}

