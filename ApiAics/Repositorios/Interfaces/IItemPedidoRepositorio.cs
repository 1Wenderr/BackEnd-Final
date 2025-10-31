using ApiAics.Models;

namespace ApiAics.Repositorios.Interfaces
{
    public interface IItemPedidoRepositorio
    {
        Task<ItemPedidoModel> Adicionar(ItemPedidoModel itemPedidoModel);
        Task<bool> Apagar(int id);
        Task<ItemPedidoModel> Atualizar(ItemPedidoModel itemPedidoModel, int id);
        Task<ItemPedidoModel> BuscarPorId(int id);
        Task<List<ItemPedidoModel>> BuscarPorPedido(int pedidoId);
        Task<List<ItemPedidoModel>> BuscarTodosItens();
    }
}
