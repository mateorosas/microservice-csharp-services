using Newtonsoft.Json;
using System.Net;
using System.Net.Http.Headers;
using template_data_net9.Models;
using template_data_net9.Service.Contracts;
using static manage_scale_funtions.Service.GenerateToken;

namespace template_data_net9.Service
{

    public class Client : IClient
    {
        private readonly HttpClient _httpClient;
        private readonly IGenerateToken _generateToken;

        public Client(HttpClient httpClient, IGenerateToken generateToken)
        {
            _httpClient = httpClient;
            _generateToken = generateToken;
        }

        public async Task<ResponseCostumerDetailB2B> GetCostumerDetailB2B(RequestCostumerDetailB2B data)
        {
            AccessData accessData = _generateToken.GetToken();

            if (!string.IsNullOrEmpty(accessData.AccessToken))
            {
                _httpClient.DefaultRequestHeaders.Add("system", "CoEArqSolucion");
                _httpClient.DefaultRequestHeaders.Add("operation", "Entity");
                _httpClient.DefaultRequestHeaders.Add("execId", "550e8400-e29b-41d4-a716-446655440001");
                _httpClient.DefaultRequestHeaders.Add("timestamp", DateTime.Now.ToString("yyyy'-'MM'-'dd'T'HH':'mm':'ss'.'fffzzz"));
                _httpClient.DefaultRequestHeaders.Add("msgType", "Request");
                _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accessData.AccessToken);

                var response = await _httpClient.PostAsJsonAsync(Environment.GetEnvironmentVariable("URL") ?? "", data);
                var resp = response.Content.ReadAsStringAsync().Result;
                if (response.StatusCode == HttpStatusCode.OK)
                {

                    var responseObject = JsonConvert.DeserializeObject<ResponseCostumerDetailB2B>(resp);
                    if (responseObject != null && responseObject.serviceResponse != null && responseObject.serviceResponse.refResponse != null)
                    {
                        return responseObject;
                    }
                    else
                    {
                        return null!;
                    }
                }
                else
                {
                    return null!;
                }
            }
            else
            {
                return null!;
            }

        }
    }
}
