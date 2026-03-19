namespace template_data_net9.Models
{
    public class RefResponse
    {
        public string? idType { get; set; }
        public string? idNumber { get; set; }
        public string? custId { get; set; }
        public object? subsId { get; set; }
        public string? acctCode { get; set; }
        public string? cycle { get; set; }
        public string? acctName { get; set; }
        public string? serviceNumber { get; set; }
        public string? custName { get; set; }
        public string? modifyTime { get; set; }
        public string? orderId { get; set; }
        public string? status { get; set; }
        public string? codSegment { get; set; }
        public string? descSegment { get; set; }
        public string? descSubSegment { get; set; }
        public string? paymentType { get; set; }
        public string? offerCode { get; set; }
        public string? offer { get; set; }
        public string? simCard { get; set; }
        public string? imei { get; set; }
        public string? portability { get; set; }
        public string? numFun { get; set; }
        public string? startDateFun { get; set; }
        public string? endDateFun { get; set; }
        public string? specialDate { get; set; }
        public string? creationDateCustomer { get; set; }
        public string? creationDateSubscription { get; set; }
        public string? address { get; set; }
        public string? codeDane { get; set; }
        public string? department { get; set; }
        public string? city { get; set; }
        public string? regionId { get; set; }
        public string? township { get; set; }
        public string? lastDateRenorepo { get; set; }
        public string? quantityRenorepo { get; set; }
    }

    public class ServiceResponse
    {
        public List<RefResponse>? refResponse { get; set; }
    }

    public class ResponseCostumerDetailB2B
    {
        public DateTime? timestamp { get; set; }
        public string? message { get; set; }
        public ServiceResponse? serviceResponse { get; set; }
    }
}
