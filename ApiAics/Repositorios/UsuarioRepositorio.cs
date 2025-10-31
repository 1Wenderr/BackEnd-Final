using ApiAics.Data;
using ApiAics.Repositorios.Interfaces;
using ApiAics.Models;
using Microsoft.EntityFrameworkCore;

namespace ApiAics.Repositorios
{
    public class UsuarioRepositorio : IUsuarioRepositorio
    {

        private readonly SistemaAicsDbContext _DbContext;
        private UsuarioModel usuario;

        public UsuarioRepositorio(SistemaAicsDbContext sistemaAicsDbContext)
        {
            _DbContext = sistemaAicsDbContext;
        }
        public async Task<UsuarioModel> Adicionar(UsuarioModel usuarioModel)
        {
            await _DbContext.Usuarios.AddAsync(usuarioModel);
            await _DbContext.SaveChangesAsync();

            return usuarioModel;
        }

        public async Task<bool> Apagar(int id)
        {
            UsuarioModel usuarioporId = await BuscarPorId(id);
            if (usuarioporId == null) {
                throw new Exception($"Usuário do Id {id} não foi encontrado");
        }
            _DbContext.Usuarios.Remove(usuarioporId);
            await _DbContext.SaveChangesAsync();
            return true;
        }

        public async Task<UsuarioModel> Atualizar(UsuarioModel usuarioModel, int id)
        {
            UsuarioModel usuarioPorId = await BuscarPorId(id);
            if (usuarioPorId == null)
            {
                throw new Exception($"Usuário do Id {id} não foi encontrado");
            }
            usuarioPorId.Nome = usuarioModel.Nome;
            usuarioPorId.Email = usuarioModel.Email;
            usuarioPorId.Senha = usuarioModel.Senha;
            usuarioPorId.Endereco = usuarioModel.Endereco;
            usuarioPorId.CPF = usuarioModel.CPF;
            usuarioPorId.Telefone = usuarioModel.Telefone;
            
            _DbContext.Usuarios.Update(usuarioPorId);
            await _DbContext.SaveChangesAsync();
            return usuarioPorId;
        }

        public async Task<UsuarioModel> BuscarPorId(int id)
        {
            return await _DbContext.Usuarios.FirstOrDefaultAsync(x => x.Id == id);
        }

         public async Task<List<UsuarioModel>> BuscarTodosUsuarios()
        {
            return await _DbContext.Usuarios.ToListAsync();
        }

        public async Task<UsuarioModel> BuscarPorEmail(string email)
        {
            return await _DbContext.Usuarios.FirstOrDefaultAsync(x => x.Email == email);
        }
    }
}
