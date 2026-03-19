using MassiveCustomCcc.Domain.Interfaces;
using Microsoft.Extensions.Configuration;
using MassiveCustomCcc.Domain.Entities;
using System.Net.Http.Json;

namespace MassiveCustomCcc.Infrastructure
{
    public class ApiEva : IApiEva
    {
        private readonly HttpClient _httpClient;
        private readonly IGetTokenEva _getTokenEva;
        private readonly string _endpointTelefonica;
        private readonly string _endpointEva;

        public ApiEva(
            IConfiguration configuration,
            HttpClient httpClient,
            IGetTokenEva getTokenEva)
        {
            _httpClient         = httpClient;
            _getTokenEva        = getTokenEva;
            _endpointTelefonica = configuration["HttpConfig:endpointCcc"] ?? string.Empty;
            _endpointEva        = configuration["HttpConfig:endpointEvaFointermittence"] ?? string.Empty;
        }


        private const int MaxConcurrency = 5;

        public async Task<List<Notifications>> SendNotifications(List<User> messages)
        {
            var urlEva = _endpointTelefonica + _endpointEva;
            var token  = await _getTokenEva.GetTokenAsync();

            _httpClient.DefaultRequestHeaders.Clear();
            _httpClient.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
            _httpClient.DefaultRequestHeaders.Add("application", "INC");

            var semaphore = new SemaphoreSlim(MaxConcurrency);

            var tasks = messages.Select(async message =>
            {
                await semaphore.WaitAsync();
                try
                {
                    var dto      = ConvertToDto(message);
                    var response = await _httpClient.PostAsJsonAsync(urlEva, dto);

                    return new Notifications
                    {
                        Name       = message.Name,
                        Phone      = message.Phone,
                        ProcessId  = message.ProcessId,
                        Cai        = message.Cai,
                        Address    = message.Address,
                        City       = message.City,
                        Code       = (int)response.StatusCode,
                        Message    = await response.Content.ReadAsStringAsync(),
                        NotifiedAt = DateTime.Now
                    };
                }
                finally
                {
                    semaphore.Release();
                }
            });

            return [.. await Task.WhenAll(tasks)];
        }

        private static object ConvertToDto(User item)
        {
            return new
            {
                dinamicTemplateId = "15",
                phoneNumber       = long.Parse(item.Phone),
                data = new
                {
                    nombre    = item.Name,
                    direccion = item.Address
                }
            };
        }
    }
}
