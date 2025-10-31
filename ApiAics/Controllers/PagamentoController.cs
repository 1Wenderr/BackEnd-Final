using ApiAics.Models;
using ApiAics.Repositorios.Interfaces;
using Microsoft.AspNetCore.Mvc;
using ApiAics.Enums;
using System.Threading.Tasks;

namespace ApiAics.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PagamentoController : ControllerBase
    {
        private readonly IPagamentoRepositorio _pagamentoRepositorio;

        public PagamentoController(IPagamentoRepositorio pagamentoRepositorio)
        {
            _pagamentoRepositorio = pagamentoRepositorio;
        }

        [HttpGet]
        public async Task<ActionResult> BuscarTodos()
        {
            var pagamentos = await _pagamentoRepositorio.BuscarTodos();
            return Ok(pagamentos);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult> BuscarPorId(int id)
        {
            var pagamento = await _pagamentoRepositorio.BuscarPorId(id);
            if (pagamento == null) return NotFound($"Pagamento com ID {id} não encontrado.");
            return Ok(pagamento);
        }

        [HttpPost]
        public async Task<ActionResult> Adicionar([FromBody] PagamentoModel pagamentoModel)
        {
            if (pagamentoModel == null) return BadRequest("Dados do pagamento obrigatórios.");

            if (pagamentoModel.ProdutoId <= 0)
                return BadRequest("ProdutoId é obrigatório.");

            try
            {
                var criado = await _pagamentoRepositorio.Adicionar(pagamentoModel);
                return CreatedAtAction(nameof(BuscarPorId), new { id = criado.Id }, criado);
            }
            catch (System.Exception ex)
            {
                // Logar ex.Message no logger real se tiver
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPut("{id}")]
        public async Task<ActionResult> Atualizar(int id, [FromBody] PagamentoModel pagamentoModel)
        {
            try
            {
                pagamentoModel.Id = id;
                var atualizado = await _pagamentoRepositorio.Atualizar(pagamentoModel, id);
                return Ok(atualizado);
            }
            catch (System.Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPatch("{id}/status")]
        public async Task<ActionResult> AtualizarStatus(int id, [FromBody] StatusPagamento novoStatus)
        {
            var ok = await _pagamentoRepositorio.AtualizarStatus(id, novoStatus);
            if (!ok) return NotFound($"Pagamento com ID {id} não encontrado.");
            return Ok($"Status atualizado para {novoStatus}");
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> Apagar(int id)
        {
            var ok = await _pagamentoRepositorio.Apagar(id);
            if (!ok) return NotFound($"Pagamento com ID {id} não encontrado.");
            return NoContent();
        }
    }
}
