namespace template_data_net9.Models
{
    public class RequestCostumerDetailB2B
    {
        public string? acctCode { get; set; }
        public string? idType { get; set; }
        public string? idNumber { get; set; }
        public List<string>? listServiceNumber { get; set; }
        public string? simCard { get; set; }
        public string? imei { get; set; }
        public int? row { get; set; }
    }
}
