using template_data_net9.Application.Contracts;
using template_data_net9.Data.Contracts;
using template_data_net9.Models.Entities;
using template_data_net9.Utilities;

namespace template_data_net9.Application
{
    public class Handler : ResultResponse, IHandler
    {
        private readonly IRepository _repository;

        public Handler(IRepository repository)
        {
            _repository = repository;
        }

        public async Task<Result<List<InfoTabla>>> GetDataAsync()
        {
            var response = await _repository.GetDataAsync();
            return Ok("Succes", response);
        }


        public async Task<Result<InfoTabla>> GetDataByIdAsync(int id)
        {
            if (id <= 0)         
            {
                return Error<InfoTabla>("Id no valido", null!);
            }

            var response = await _repository.GetDataByIdAsync(id);

            if (response == null)
            {
                return Error<InfoTabla>("No se encontró información", null!);
            }

            return Ok("Succes", response);
        }

        public async Task<Result<bool>> AddDataAsync(InfoTabla data)
        {
            var response = await _repository.AddDataAsync(data);

            if (!response)
            {
                return Error("No se guardaron los datos", false);
            }

            return Ok("Succes", response);
        }

        public async Task<Result<bool>> UpdatetDataAsync(InfoTabla data)
        {
            var response = await _repository.UpdatetDataAsync(data);

            if (!response)
            {
                return Error("No se actualizaron los datos", false);
            }

            return Ok("Succes", response);
        }

        public async Task<Result<bool>> DeletetDataAsync(int id)
        {
            if (id <= 0)
            {
                return Error("Id no valido", false);
            }

            var response = await _repository.DeletetDataAsync(id);

            if (!response)
            {
                return Error("No se eliminaron los datos", false);
            }

            return Ok("Succes", response);
        }
    }
}
