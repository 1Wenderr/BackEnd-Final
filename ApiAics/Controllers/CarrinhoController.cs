using ApiAics.Models;
using ApiAics.Repositorios.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ApiAics.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CarrinhoController : Controller
    {
        private readonly ICarrinhoRepositorio _carrinhoRepositorio;
        public CarrinhoController(ICarrinhoRepositorio carrinhoRepositorio)
        {
            _carrinhoRepositorio = carrinhoRepositorio;
        }

        [HttpGet]
        public async Task<ActionResult<List<CarrinhoModel>>> BuscarTodosCarrinhos()
        {
            List<CarrinhoModel> carrinhos = await _carrinhoRepositorio.BuscarTodosCarrinhos();
            return Ok(carrinhos);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<CarrinhoModel>> BuscarPorId(int id)
        {
            CarrinhoModel carrinho = await _carrinhoRepositorio.BuscarPorId(id);
            return Ok(carrinho);
        }

        [HttpPost]
        public async Task<ActionResult<CarrinhoModel>> Adicionar([FromBody] CarrinhoModel carrinhoModel)
        {
            CarrinhoModel carrinho = await _carrinhoRepositorio.Adicionar(carrinhoModel);
            return Ok(carrinho);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<CarrinhoModel>> Atualizar(int id, [FromBody] CarrinhoModel carrinhoModel)
        {
            carrinhoModel.Id = id;
            CarrinhoModel carrinho = await _carrinhoRepositorio.Atualizar(carrinhoModel, id);
            return Ok(carrinho);
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<CarrinhoModel>> Apagar(int id)
        {
            bool apagado = await _carrinhoRepositorio.Apagar(id);
            return Ok(apagado);
        }
    }
}
