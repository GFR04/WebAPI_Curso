using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using WEBAPI.Data;
using WEBAPI.DTO.Marca;
using WEBAPI.Models;

namespace WEBAPI.Services.Marca
{
    public class MarcaService : IMarcaInterface
    {
        private readonly AppDbContext _context;
        public MarcaService(AppDbContext context)
        {
            _context = context;
        }
        public async Task<ResponseModel<MarcaModel>> BuscarMarcaPorId(int idMarca)
        {
            ResponseModel<MarcaModel> resposta = new ResponseModel<MarcaModel>();
            try
            {
                var marca = await _context.Marca.FirstOrDefaultAsync(marcaBanco => marcaBanco.idMarca == idMarca);

                if (marca == null) 
                {
                    resposta.Mensagem = "Nenhuma Marca encontrada";
                    return resposta;
                }
                resposta.Dados = marca;
                resposta.Mensagem = "Marca encontrada";
                return resposta;
            }
            catch (Exception ex) 
            { 
                resposta.Mensagem = ex.Message;
                resposta.Status = false;
                return resposta;
            }
        }

        public async Task<ResponseModel<MarcaModel>> BuscarMarcaPorIdCarro(int idCarro)
        {
            ResponseModel<MarcaModel> resposta = new ResponseModel<MarcaModel>();
            try
            {
                var carro = await _context.Carro
                    .Include(c => c.Marca)
                    .FirstOrDefaultAsync(carroBanco => carroBanco.idCarro == idCarro);

                if (carro == null)
                {
                    resposta.Mensagem = "Nenhum marca encontrado";
                    return resposta;
                }

                resposta.Dados = carro.Marca;
                resposta.Mensagem = "Marca Encontrado";
                return resposta;
            }
            catch (Exception ex)
            {
                resposta.Mensagem = ex.Message;
                resposta.Status = false;
                return resposta;
            }
        }

        public async Task<ResponseModel<List<MarcaModel>>> CriarMarca(MarcaCriacaoDTO marcaCriacaoDTO)
        {
            ResponseModel<List<MarcaModel>> resposta = new ResponseModel<List<MarcaModel>> ();

            try
            {
                var marca = new MarcaModel()
                {

                    Nome = marcaCriacaoDTO.NomeMarca,
                    Creator = marcaCriacaoDTO.Creator
                };
                _context.Add(marca);
                await _context.SaveChangesAsync();

                resposta.Dados = await _context.Marca.ToListAsync();
                resposta.Mensagem = "Marca Criada com Sucesso!";
                return resposta;
            }
            catch (Exception ex) {
                resposta.Mensagem = ex.Message;
                resposta.Status = false;
                return resposta;
            }
        }

        public async Task<ResponseModel<List<MarcaModel>>> EditarMarca(MarcaEdicaoDTO marcaEdicaoDTO)
        {
            ResponseModel<List<MarcaModel>> resposta = new ResponseModel<List<MarcaModel>>();

            try
            {

                var marca = await _context.Marca.FirstOrDefaultAsync(marcaBanco => marcaBanco.idMarca == marcaEdicaoDTO.idMarca);
                if (marca == null)
                {
                    resposta.Mensagem = "Nenhum autor localizado!";
                    return resposta;
                }

                marca.Nome = marcaEdicaoDTO.Nome;
                marca.idMarca = marcaEdicaoDTO.idMarca;
                marca.Creator = marcaEdicaoDTO.Creator;

                _context.Update(marca);
                await _context.SaveChangesAsync();

                resposta.Dados = await _context.Marca.ToListAsync();
                resposta.Mensage = "Marca editada!";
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

        public async Task<ResponseModel<List<MarcaModel>>> ExcluirMarca(int idMarca)
        {
            ResponseModel<List<MarcaModel>> resposta = new ResponseModel<List<MarcaModel>>();

            try
            {
                var marca = _context.Marca.FirstOrDefaultAsync(marcaBanco => marcaBanco.idMarca == idMarca);

                if (marca == null) {
                    resposta.Mensagem = "Nenhum autor localizado!";
                    return resposta;
                }

                _context.Remove(marca);
                await _context.SaveChangesAsync();
   
                resposta.Dados = await _context.Marca.ToListAsync();
                resposta.Mensage = "Marca Removida!";
                return resposta;
            }
            catch (Exception ex)
            {
                resposta.Mensagem = ex.Message;
                resposta.Status = false;
                return resposta;
            };
        }

        public async Task<ResponseModel<List<MarcaModel>>> ListarMarcas()
        {
            ResponseModel<List<MarcaModel>> resposta = new ResponseModel<List<MarcaModel>>();
            try
            {

                var Marcas = await _context.Marca.ToListAsync();

                resposta.Dados = Marcas;
                resposta.Mensagem = "Todas as marcas foram retornadas";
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
