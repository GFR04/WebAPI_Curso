using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WEBAPI.DTO.Carro;
using WEBAPI.Models;
using WEBAPI.Services.Carro;

namespace WEBAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CarroController : ControllerBase
    {
        private readonly ICarroInterface _carroInterface;
        public CarroController(ICarroInterface carroInterface)
        {
            _carroInterface = carroInterface;
        }

        [HttpGet("ListarCarros")]
        public async Task<ActionResult<ResponseModel<List<CarroModel>>>> ListarCarros()
        {
            var carros = await _carroInterface.ListarCarros();
            return Ok(carros);
        }

        [HttpGet("BuscarCarroPorID/{idCarro}")]
        public async Task<ActionResult<ResponseModel<CarroModel>>> BuscarMarcaPorId(int idCarro)
        {
            var carro = await _carroInterface.BuscarCarroPorId(idCarro);
            return Ok(carro);
        }

        [HttpGet("BuscarCarroPorIdMarca/{idCarro}")]
        public async Task<ActionResult<ResponseModel<CarroModel>>> BuscarCarroPorIdMarca(int idCarro)
        {
            var marca = await _carroInterface.BuscarCarroPorIdMarca(idCarro);
            return Ok(marca);
        }

        [HttpPost("CriarCarro")]
        public async Task<ActionResult<ResponseModel<List<CarroModel>>>> CriarCarro(CarroCriacaoDTO carroEdicaoDTO)
        {
            var Carro = await _carroInterface.CriarCarro(carroEdicaoDTO);
            return Ok(Carro);
        }
        [HttpPut("EditarCarro")]
        public async Task<ActionResult<ResponseModel<List<CarroModel>>>> EditarCarro(CarroEdicaoDTO carroEdicaoDTO)
        {
            var Carro = await _carroInterface.EditarCarro(carroEdicaoDTO);
            return Ok(Carro);
        }
        [HttpDelete("RemoverCarro")]
        public async Task<ActionResult<ResponseModel<CarroModel>>> ExcluirCarro(int idCarro)
        {
            var Carro = await _carroInterface.ExcluirCarro(idCarro);
            return Ok(Carro);
        }
    }
}
