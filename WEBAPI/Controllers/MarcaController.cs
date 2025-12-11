using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using WEBAPI.DTO.Marca;
using WEBAPI.Models;
using WEBAPI.Services.Marca;

namespace WEBAPI.Controllers
{
    public class MarcaController : Controller
    {

        private readonly IMarcaInterface _marcaInterface;
        public MarcaController(IMarcaInterface marcaInterface)
        {
            _marcaInterface = marcaInterface;
        }

        [HttpGet("ListarMarcas")]
        public async Task<ActionResult<ResponseModel<List<MarcaModel>>>> ListarMarcas()
        {
            var marcas = await _marcaInterface.ListarMarcas();
            return Ok(marcas);
        }

        [HttpGet("BuscarMarcaPorID/{idMarca}")]
        public async Task<ActionResult<ResponseModel<MarcaModel>>> BuscarMarcaPorId(int idMarca)
        {
            var marca = await _marcaInterface.BuscarMarcaPorId(idMarca);
            return Ok(marca);
        }

        [HttpGet("BuscarModeloPorIdCarro/{idCarro}")]
        public async Task<ActionResult<ResponseModel<MarcaModel>>> BuscarModeloPorIdCarro(int idCarro)
        {
            var modelo = await _marcaInterface.BuscarMarcaPorIdCarro(idCarro);
            return Ok(modelo);
        }

        [HttpPost("CriarMarca")]
        public async Task<ActionResult<ResponseModel<List<MarcaModel>>>> CriarMarca(MarcaCriacaoDTO marcaCriacaoDTO) 
        {
            var Marca = await _marcaInterface.CriarMarca(marcaCriacaoDTO);
            return Ok(Marca);   
        }
        [HttpPut("EditarMarca")]
        public async Task<ActionResult<ResponseModel<List<MarcaModel>>>> EditarMarca (MarcaEdicaoDTO marcaEdicaoDTO) 
        {
            var Marca = await _marcaInterface.EditarMarca(marcaEdicaoDTO);
            return Ok(Marca);
        }
        [HttpDelete("RemoverMarca")]
        public async Task<ActionResult<ResponseModel<MarcaModel>>> ExcluirMarca (int idMarca)
        {
            var Marca = await _marcaInterface.ExcluirMarca(idMarca);
            return Ok(Marca);
        }
    }
}
