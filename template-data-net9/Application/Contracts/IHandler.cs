using template_data_net9.Models.Entities;
using template_data_net9.Utilities;

namespace template_data_net9.Application.Contracts
{
    public interface IHandler
    {
        Task<Result<bool>> AddDataAsync(InfoTabla data);
        Task<Result<bool>> DeletetDataAsync(int id);
        Task<Result<List<InfoTabla>>> GetDataAsync();
        Task<Result<InfoTabla>> GetDataByIdAsync(int id);
        Task<Result<bool>> UpdatetDataAsync(InfoTabla data);
    }
}