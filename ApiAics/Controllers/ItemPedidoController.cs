using ApiAics.Models;
using ApiAics.Repositorios.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ApiAics.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ItemPedidoController : ControllerBase
    {
        private readonly IItemPedidoRepositorio _itemPedidoRepositorio;
        public ItemPedidoController(IItemPedidoRepositorio itemPedidoRepositorio)
        {
            _itemPedidoRepositorio = itemPedidoRepositorio;
        }

        [HttpGet("pedido/{pedidoId}")]
        public async Task<ActionResult<List<ItemPedidoModel>>> BuscarPorPedido(int pedidoId)
        {
            var itensPedido = await _itemPedidoRepositorio.BuscarPorPedido(pedidoId);
            return Ok(itensPedido);
        }

        [HttpGet]
        public async Task<ActionResult<List<ItemPedidoModel>>> BuscarTodosItens()
        {
            var itensPedido = await _itemPedidoRepositorio.BuscarTodosItens();
            return Ok(itensPedido);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ItemPedidoModel>> BuscarPorId(int id)
        {
            var itemPedido = await _itemPedidoRepositorio.BuscarPorId(id);
            if (itemPedido == null) return NotFound($"ItemPedido com Id {id} não encontrado.");
            return Ok(itemPedido);
        }

        [HttpPost]
        public async Task<ActionResult<ItemPedidoModel>> Adicionar([FromBody] ItemPedidoModel itemPedidoModel)
        {
            var itemPedido = await _itemPedidoRepositorio.Adicionar(itemPedidoModel);
            return CreatedAtAction(nameof(BuscarPorId), new { id = itemPedido.Id }, itemPedido);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<ItemPedidoModel>> Atualizar(int id, [FromBody] ItemPedidoModel itemPedidoModel)
        {
            try
            {
                var itemPedido = await _itemPedidoRepositorio.Atualizar(itemPedidoModel, id);
                return Ok(itemPedido);
            }
            catch (Exception ex)
            {
                return NotFound(ex.Message);
            }
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> Apagar(int id)
        {
            try
            {
                await _itemPedidoRepositorio.Apagar(id);
                return NoContent(); // 204
            }
            catch (Exception ex)
            {
                return NotFound(ex.Message);
            }
        }
    }
}
