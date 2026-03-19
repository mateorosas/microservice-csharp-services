using template_data_net9.Models.Entities;
using template_data_net9.Utilities;

namespace template_data_net9.Business.Contracts
{
    public interface IBusinessLogic
    {
        Task<Result<bool>> LogicaDeNegocio(InfoTabla data);
    }
}
