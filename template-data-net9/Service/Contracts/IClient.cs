using template_data_net9.Models;

namespace template_data_net9.Service.Contracts
{
    public interface IClient
    {
        Task<ResponseCostumerDetailB2B> GetCostumerDetailB2B(RequestCostumerDetailB2B data);
    }
}
