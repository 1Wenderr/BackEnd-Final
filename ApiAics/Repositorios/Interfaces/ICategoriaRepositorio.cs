using ApiAics.Models;

namespace ApiAics.Repositorios.Interfaces
{
    public interface ICategoriaRepositorio
    {
        Task<CategoriaModel> Adicionar(CategoriaModel categoriaModel);
        Task<bool> Apagar(int id);
        Task<CategoriaModel> Atualizar(CategoriaModel categoriaModel, int id);
        Task<CategoriaModel> BuscarPorId(int id);
        Task<List<CategoriaModel>> BuscarTodasCategorias();
    }
}
