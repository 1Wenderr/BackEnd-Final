using ApiAics.Models;

namespace ApiAics.Repositorios.Interfaces
{
    public interface IProdutoRepositorio
    {
        Task<ProdutoModel> Adicionar(ProdutoModel produtoModel);
        Task<bool> Apagar(int id);
        Task<ProdutoModel> Atualizar(ProdutoModel produtoModel, int id);
        Task<ProdutoModel> BuscarPorId(int id);
        Task<List<ProdutoModel>> BuscarTodosProdutos();
    }
}
