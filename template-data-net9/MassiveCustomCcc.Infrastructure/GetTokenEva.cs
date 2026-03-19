using MassiveCustomCcc.Domain.Interfaces;
using Microsoft.Extensions.Configuration;
using System.Net.Http.Json;
using System.Text.Json.Serialization;

namespace MassiveCustomCcc.Infrastructure
{
    public class GetTokenEva : IGetTokenEva
    {
        private readonly HttpClient _httpClient;
        private readonly string _endpointCcc;
        private readonly string _endpointToken;
        private readonly string _tokenKey;

        public GetTokenEva(IConfiguration configuration, HttpClient httpClient)
        {
            _httpClient    = httpClient;
            _endpointCcc   = configuration["HttpConfig:endpointCcc"] ?? string.Empty;
            _endpointToken = configuration["HttpConfig:endpointEvaToken"] ?? string.Empty;
            _tokenKey      = configuration["HttpConfig:tokenKey"] ?? string.Empty;
        }

        public async Task<string> GetTokenAsync()
        {
            var url = _endpointCcc + _endpointToken;

            _httpClient.DefaultRequestHeaders.Clear();
            _httpClient.DefaultRequestHeaders.Add("token", _tokenKey);
            _httpClient.DefaultRequestHeaders.Add("application", "INC");

            var body = new { hiddenContext = new { phoneNumber = "string" } };
            var response = await _httpClient.PostAsJsonAsync(url, body);

            response.EnsureSuccessStatusCode();

            var result = await response.Content.ReadFromJsonAsync<TokenResponse>();
            return result?.Token ?? string.Empty;
        }

        private sealed class TokenResponse
        {
            [JsonPropertyName("access_token")]
            public string? Token { get; set; }
        }
    }
}
