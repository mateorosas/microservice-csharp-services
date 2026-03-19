using Newtonsoft.Json;
using template_data_net9.Models;
using static manage_scale_funtions.Service.GenerateToken;

namespace manage_scale_funtions.Service
{
    public class GenerateToken: IGenerateToken
    {
        private readonly HttpClient _httpClient;

        public GenerateToken(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public AccessData GetToken()
        {
            AccessData token = new();
            try
            {
                HttpResponseMessage response = _httpClient.PostAsync(Environment.GetEnvironmentVariable("URL_TOKEN"), null).Result;
                var resp = response.Content.ReadAsStringAsync().Result;
                token = JsonConvert.DeserializeObject<AccessData>(resp)!;
            }
            catch
            {
                return null!;
               throw;
            }

            return token;

        }

        public interface IGenerateToken
        {
            AccessData GetToken();
        }
    }
}
