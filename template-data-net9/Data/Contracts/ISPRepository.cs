using template_data_net9.Models.Entities;

namespace template_data_net9.Data.Contracts
{
    public interface ISPRepository
    {
        Task<List<InfoTabla>> GetDataByIdAsync(int id);
        Task<(bool, int)> GetDataByIdOutputAsync(string nombre);
    }
}