using template_data_net9.Models.Entities;
using template_data_net9.Utilities;

namespace template_data_net9.Data.Contracts
{
    public interface IRepository
    {
        Task<List<InfoTabla>> GetDataAsync();
        Task<InfoTabla> GetDataByIdAsync(int id);
        Task<bool> AddDataAsync(InfoTabla data);
        Task<bool> UpdatetDataAsync(InfoTabla data);
        Task<bool> DeletetDataAsync(int id);
    }
}
