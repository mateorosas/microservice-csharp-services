using MassiveCustomCcc.Domain.Entities;
using MassiveCustomCcc.Domain.Interfaces;
using Microsoft.Extensions.Logging;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace MassiveCustomCcc.Infrastructure
{
    public class GetTokenAsync : IGetTokenAsync
    {
        private readonly string _endpointApi;
        private readonly string _endpointToken;
        private readonly HttpClient _httpClient;
        private readonly ILogger<GetTokenAsync> _logger;
        private readonly IGetTokenAsync _token;

        public GetTokenAsync(HttpClient client, ILogger<GetTokenAsync> logger, IGetTokenAsync token)
        {
            _httpClient = client;
            _logger = logger;
            _endpointApi = Environment.GetEnvironmentVariable("Httpconfig::endpointCcc") ?? "www.telefonica.com";
            _endpointToken = Environment.GetEnvironmentVariable("Httpconfig::endpointEvaToken") ?? "/token";
            _token = token;
        }

        public async Task<string> GetToken()
        {
            var pathNotification = _endpointApi + _endpointToken;

            try
            {
                _httpClient.DefaultRequestHeaders.Clear();
                _httpClient.DefaultRequestHeaders.Add("token", "76F6FED35FDB74D4");
                _httpClient.DefaultRequestHeaders.Add("application", "INC");
                _httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                var tokenRequest = new TokenRequestDto();
                tokenRequest.test = "test";

                string requestBodyJson = JsonSerializer.Serialize(tokenRequest);
                var content = new StringContent(requestBodyJson, Encoding.UTF8, "application/json");

                var response = await _httpClient.PostAsync(pathNotification, content);
                response.EnsureSuccessStatusCode();

                var responseContent = await response.Content.ReadAsStringAsync();
                var tokenResponse = JsonSerializer.Deserialize<TokenResponseDto>(responseContent);

                return tokenResponse?.access_token ?? "fallback-token";
            }
            catch (HttpRequestException e)
            {
                _logger.LogError(e, "Error - error-fallback-token");
                // Return a fallback token instead of throwing
                return "error-fallback-token";
            }
            catch (TimeoutException e)
            {
                _logger.LogError(e, "Error - timeout-fallback-token");
                // Return a fallback token instead of throwing
                return "timeout-fallback-token";
            }
            catch (Exception e)
            {
                _logger.LogError(e, "Error - general-error-fallback-token");
                // Return a fallback token instead of throwing
                return "general-error-fallback-token";
            }
        }
    }
}
