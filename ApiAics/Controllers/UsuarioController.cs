using ApiAics.Models;
using ApiAics.Repositorios.Interfaces;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ApiAics.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsuarioController : ControllerBase
    {
        private readonly IUsuarioRepositorio _usuarioRepositorio;

        public UsuarioController(IUsuarioRepositorio usuarioRepositorio)
        {
            _usuarioRepositorio = usuarioRepositorio;
        }

        [HttpGet]
        public async Task<ActionResult<List<UsuarioModel>>> BuscarTodosUsuarios()
        {
            var usuarios = await _usuarioRepositorio.BuscarTodosUsuarios();
            return Ok(usuarios);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<UsuarioModel>> BuscarPorId(int id)
        {
            var usuario = await _usuarioRepositorio.BuscarPorId(id);
            if (usuario == null) return NotFound();
            return Ok(usuario);
        }

        [HttpPost("registrar")]
        public async Task<ActionResult> Registrar([FromBody] UsuarioModel usuarioModel)
        {
            // 🔓 Salva senha em texto puro (apenas para fins acadêmicos)
            var novoUsuario = await _usuarioRepositorio.Adicionar(usuarioModel);
            return Ok(new { novoUsuario.Id, novoUsuario.Nome, novoUsuario.Email });
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<UsuarioModel>> Atualizar(int id, [FromBody] UsuarioModel usuarioModel)
        {
            usuarioModel.Id = id;
            var atualizado = await _usuarioRepositorio.Atualizar(usuarioModel, id);
            return Ok(new { atualizado.Id, atualizado.Nome, atualizado.Email });
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> Apagar(int id)
        {
            bool apagado = await _usuarioRepositorio.Apagar(id);
            if (!apagado) return NotFound();
            return NoContent();
        }

        // ✅ Endpoint para pegar dados do usuário logado
        [HttpGet("me")]
        public async Task<ActionResult<UsuarioModel>> ObterPerfil()
        {
            var email = User?.Identity?.Name;

            if (string.IsNullOrEmpty(email))
                return Unauthorized("Token inválido ou ausente.");

            var usuario = await _usuarioRepositorio.BuscarPorEmail(email);
            if (usuario == null) return NotFound();

            return Ok(usuario);
        }
    }
}
