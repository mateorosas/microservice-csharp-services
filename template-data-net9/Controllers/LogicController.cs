using Microsoft.AspNetCore.Mvc;
using template_data_net9.Application.Contracts;
using template_data_net9.Business.Contracts;
using template_data_net9.Models.Entities;

namespace template_data_net9.Controllers
{
    [Route("api/template-data-net9")]
    [ApiController]

    public class LogicController : ControllerBase
    {
        private readonly IHandler _handler;
        private readonly IBusinessLogic _businessLogic;

        public LogicController(IHandler handler, IBusinessLogic businessLogic)
        {
            _handler = handler;
            _businessLogic = businessLogic;
        }

        [HttpGet("get-business-logic")]
        public async Task<IActionResult> LogicaDeNegocio(InfoTabla data)
        {
            var result = await _businessLogic.LogicaDeNegocio(data); 
            if (result.Error > 1)
            {
                return BadRequest(result);
            }
            return Ok(result);
        }

        [HttpGet("get-data")]
        public async Task<IActionResult> GetDataAsync()
        {
            var result = await _handler.GetDataAsync();
            if (result.Error > 1)
            {
                return BadRequest(result);
            }
            return Ok(result);
        }

        [HttpGet("get-data-by-id")]
        public async Task<IActionResult> GetDataByIdAsync(int id)
        {
            var result = await _handler.GetDataByIdAsync(id);
            if (result.Error > 1)
            {
                return BadRequest(result);
            }
            return Ok(result);
        }

        [HttpPost("add-data")]
        public async Task<IActionResult> AddDataAsync([FromBody] InfoTabla data)
        {
            var result = await _handler.AddDataAsync(data);
            if (result.Error > 1)
            {
                return BadRequest(result);
            }
            return Ok(result);
        }

        [HttpPut("update-data")]
        public async Task<IActionResult> UpdatetDataAsync([FromBody] InfoTabla data)
        {
            var result = await _handler.UpdatetDataAsync(data);
            if (result.Error > 1)
            {
                return BadRequest(result);
            }
            return Ok(result);
        }

        [HttpDelete("delete-data")]
        public async Task<IActionResult> DeletetDataAsync(int id)
        {
            var result = await _handler.DeletetDataAsync(id);
            if (result.Error > 1)
            {
                return BadRequest(result);
            }
            return Ok(result);
        }

    }
}
