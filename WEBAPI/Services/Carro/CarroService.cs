using Microsoft.EntityFrameworkCore;
using WEBAPI.Data;
using WEBAPI.DTO.Carro;
using WEBAPI.Models;

namespace WEBAPI.Services.Carro
{
    public class CarroService : ICarroInterface
    {
        private readonly AppDbContext _context;
        public CarroService(AppDbContext context)
        {
            _context = context;
        }

        public AppDbContext Context { get; }

        public async Task<ResponseModel<CarroModel>> BuscarCarroPorId(int idCarro)
        {
            ResponseModel<CarroModel> resposta = new ResponseModel<CarroModel>();
            try
            {

                var carro = await _context.Carro
                    .FirstOrDefaultAsync(carroBanco => carroBanco.idCarro == idCarro);

                if (carro == null)
                {
                    resposta.Mensagem = "Nenhuma carro encontrada";
                    return resposta;
                }
                resposta.Dados = carro;
                resposta.Mensagem = "carro encontrada";
                return resposta;
            }
            catch (Exception ex)
            {
                resposta.Mensagem = ex.Message;
                resposta.Status = false;
                return resposta;
            }
        }

        public async Task<ResponseModel<List<CarroModel>>> BuscarCarroPorIdMarca(int idCarro)
        {
            ResponseModel<List<CarroModel>> resposta = new ResponseModel<List<CarroModel>>();
            try
            {
                var carro = await _context.Carro
                    .Include(m => m.Marca)
                    .Where(marcaBanco => marcaBanco.Marca.idMarca == idCarro)
                    .ToListAsync();

                if (carro == null)
                {
                    resposta.Mensagem = "Nenhum carro encontrado";
                    return resposta;
                }

                resposta.Dados = carro;
                resposta.Mensagem = "Carro Encontrado";
                return resposta;
            }
            catch (Exception ex)
            {
                resposta.Mensagem = ex.Message;
                resposta.Status = false;
                return resposta;
            }
        }

        public async Task<ResponseModel<List<CarroModel>>> CriarCarro(CarroCriacaoDTO carroCriacaoDTO)
        {
            ResponseModel<List<CarroModel>> resposta = new ResponseModel<List<CarroModel>>();

            try
            {
                var marca = await _context.Marca
                    .FirstOrDefaultAsync(marcaBanco => marcaBanco.idMarca == carroCriacaoDTO.idCarro);

                if (marca == null)
                {
                    resposta.Mensagem = "Nenhum carro da marca encontrado";
                    return resposta;
                }

                var carro = new CarroModel()
                {
                    idCarro = carroCriacaoDTO.idCarro,
                    Nome = carroCriacaoDTO.Nome
                };

                _context.Add(carro);
                await _context.SaveChangesAsync();

                resposta.Dados = await _context.Carro.Include(m => m.Marca).ToListAsync();
                return resposta;
            }
            catch (Exception ex)
            {
                resposta.Mensagem = ex.Message;
                resposta.Status = false;
                return resposta;
            }
        }

        public async Task<ResponseModel<List<CarroModel>>> EditarCarro(CarroEdicaoDTO carroEdicaoDTO)
        {
            ResponseModel<List<CarroModel>> resposta = new ResponseModel<List<CarroModel>>();

            try
            {

                var carro = await _context.Carro
                    .Include(m => m.Marca)
                    .FirstOrDefaultAsync(carroBanco => carroBanco.idCarro == carroEdicaoDTO.idCarro);

                var marca = await _context.Marca.FirstOrDefaultAsync(marcaBanco => marcaBanco.idMarca == carroEdicaoDTO.idCarro);

                if (carro == null)
                {
                    resposta.Mensagem = "Nenhum autor localizado!";
                    return resposta;
                }

                if (marca == null)
                {
                    resposta.Mensagem = "Nenhum autor localizado!";
                    return resposta;
                }

                carro.Nome = carroEdicaoDTO.Nome;
                carro.idCarro = carroEdicaoDTO.idCarro;

                _context.Update(carro);
                await _context.SaveChangesAsync();

                resposta.Dados = await _context.Carro.ToListAsync();
                
                return resposta;

            }
            catch (Exception ex)
            {
                resposta.Mensagem = ex.Message;
                resposta.Status = false;
                return resposta;
            }
            ;
        }

        public async Task<ResponseModel<List<CarroModel>>> ExcluirCarro(int idCarro)
        {
            ResponseModel<List<CarroModel>> resposta = new ResponseModel<List<CarroModel>>();

            try
            {
                var carro = _context.Carro.FirstOrDefaultAsync(carroBanco => carroBanco.idCarro == idCarro);

                if (carro == null)
                {
                    resposta.Mensagem = "Nenhum autor localizado!";
                    return resposta;
                }

                _context.Remove(carro);
                await _context.SaveChangesAsync();

                resposta.Dados = await _context.Carro.ToListAsync();
                resposta.Mensage = "Marca Removida!";
                return resposta;
            }
            catch (Exception ex)
            {
                resposta.Mensagem = ex.Message;
                resposta.Status = false;
                return resposta;
            }
            ;
        }

        public async Task<ResponseModel<List<CarroModel>>> ListarCarros()
        {
            ResponseModel<List<CarroModel>> resposta = new ResponseModel<List<CarroModel>>();
            try
            {
                var carro = await _context.Carro.ToListAsync();

                resposta.Dados = carro;
                resposta.Mensage = "Todos os carros foram retornados";
                return resposta;
            }
            catch (Exception ex)
            {

                resposta.Mensagem = ex.Message;
                resposta.Status = false;
                return resposta;

            }
        }
    }
}
