using Newtonsoft.Json;

namespace template_data_net9.Models
{
    public class AccessData
    {
        [JsonProperty("access_token")]
        public string AccessToken { get; set; } = null!;

        [JsonProperty("refresh_token")]
        public string RefreshToken { get; set; } = null!;
    }
}
