using ApiAics.Models;
using ApiAics.Repositorios.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ApiAics.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ItemCarrinhoController : Controller
    {
        private readonly IItemCarrinhoRepositorio _itemCarrinhoRepositorio;
        public ItemCarrinhoController(IItemCarrinhoRepositorio itemCarrinhoRepositorio)
        {
            _itemCarrinhoRepositorio = itemCarrinhoRepositorio;
        }

        [HttpGet]
        public async Task<ActionResult<List<ItemCarrinhoModel>>> BuscarTodos()
        {
            List<ItemCarrinhoModel> itensCarrinho = await _itemCarrinhoRepositorio.BuscarTodos();
            return Ok(itensCarrinho);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ItemCarrinhoModel>> BuscarPorId(int id)
        {
            ItemCarrinhoModel itemCarrinho = await _itemCarrinhoRepositorio.BuscarPorId(id);
            return Ok(itemCarrinho);
        }

        [HttpPost]
        public async Task<ActionResult<ItemCarrinhoModel>> Adicionar([FromBody] ItemCarrinhoModel itemCarrinhoModel)
        {
            ItemCarrinhoModel itemCarrinho = await _itemCarrinhoRepositorio.Adicionar(itemCarrinhoModel);
            return Ok(itemCarrinho);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<ItemCarrinhoModel>> Atualizar(int id, [FromBody] ItemCarrinhoModel itemCarrinhoModel)
        {
            itemCarrinhoModel.Id = id;
            ItemCarrinhoModel itemCarrinho = await _itemCarrinhoRepositorio.Atualizar(itemCarrinhoModel, id);
            return Ok(itemCarrinho);
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<ItemCarrinhoModel>> Apagar(int id)
        {
            bool apagado = await _itemCarrinhoRepositorio.Apagar(id);
            return Ok(apagado);
        }
    }
}
