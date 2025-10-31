using ApiAics.Models;

namespace ApiAics.Repositorios.Interfaces

{
    public interface IItemCarrinhoRepositorio
    {
        Task<ItemCarrinhoModel> Adicionar(ItemCarrinhoModel itemCarrinhoModel);
        Task<bool> Apagar(int id);
        Task<ItemCarrinhoModel> Atualizar(ItemCarrinhoModel itemCarrinhoModel, int id);
        Task<ItemCarrinhoModel> BuscarPorId(int id);
        Task<List<ItemCarrinhoModel>> BuscarTodos();
        Task<ItemCarrinhoModel> BuscarPorCarrinhoEProduto(int carrinhoId, int produtoId);
    }
}
