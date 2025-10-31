using ApiAics.Models;

namespace ApiAics.Repositorios.Interfaces
{
    public interface IUsuarioRepositorio
    {
        Task<UsuarioModel> Adicionar(UsuarioModel usuarioModel);
        Task<bool> Apagar(int id);
        Task<UsuarioModel> Atualizar(UsuarioModel usuarioModel, int id);
        Task<UsuarioModel> BuscarPorId(int id);
        Task<List<UsuarioModel>> BuscarTodosUsuarios();
        Task<UsuarioModel> BuscarPorEmail(string email);
    }
}

