using WEBAPI.DTO.Carro;
using WEBAPI.Models;

namespace WEBAPI.Services.Carro
{
    public interface ICarroInterface
    {
        Task<ResponseModel<List<CarroModel>>> ListarCarros();
        Task<ResponseModel<CarroModel>> BuscarCarroPorId(int idMarca);
        Task<ResponseModel<List<CarroModel>>> BuscarCarroPorIdMarca(int idCarro);
        Task<ResponseModel<List<CarroModel>>> CriarCarro(CarroCriacaoDTO carroCriacaoDTO);
        Task<ResponseModel<List<CarroModel>>> EditarCarro(CarroEdicaoDTO carroEdicaoDTO);
        Task<ResponseModel<List<CarroModel>>> ExcluirCarro(int idCarro);
    }
}
