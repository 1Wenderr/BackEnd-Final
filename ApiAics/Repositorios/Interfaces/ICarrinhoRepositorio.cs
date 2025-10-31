using ApiAics.Models;

namespace ApiAics.Repositorios.Interfaces
{
    public interface ICarrinhoRepositorio
    {
        Task<CarrinhoModel> Adicionar(CarrinhoModel carrinhoModel);
        Task<bool> Apagar(int id);
        Task<CarrinhoModel> Atualizar(CarrinhoModel carrinhoModel, int id);
        Task<CarrinhoModel> BuscarPorId(int id);
        Task<List<CarrinhoModel>> BuscarTodosCarrinhos();
    }
}
