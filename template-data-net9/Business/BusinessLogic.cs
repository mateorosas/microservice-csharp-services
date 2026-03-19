using template_data_net9.Application.Contracts;
using template_data_net9.Business.Contracts;
using template_data_net9.Models.Entities;
using template_data_net9.Service.Contracts;
using template_data_net9.Utilities;

namespace template_data_net9.Business
{
    public class BusinessLogic: IBusinessLogic
    {
        private IHandler _handler;
        private IClient _client;

        public BusinessLogic(IHandler handler, IClient client) 
        {
            _handler = handler;
            _client = client;
        }

        public async Task<Result<bool>> LogicaDeNegocio(InfoTabla data)
        {
            //aqui va toda la logica de negocio haciendo consumos tanto a repositorys como a servicios
            return await _handler.AddDataAsync(data);
        }

    }
}
