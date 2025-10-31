using ApiAics.Enums;
using ApiAics.Models;

namespace ApiAics.Repositorios.Interfaces
{
    public interface IPedidoRepositorio
    {
        Task<List<PedidoModel>> BuscarTodosPedidos();
        Task<PedidoModel> BuscarPorId(int id);
        Task<PedidoModel> Adicionar(PedidoModel pedido);
        Task<PedidoModel> Atualizar(PedidoModel pedido, int id);

        // 🔹 Atualiza apenas o status do pedido
        Task<bool> AtualizarStatus(int id, StatusPedido novoStatus);
        Task<bool> Apagar(int id);

        // 🔹 Retorna pedidos de um usuário físico
        Task<List<PedidoModel>> BuscarPorUsuario(int usuarioId);

      
        // 🔹 Retorna pedidos por status (Ex: todos os “Enviados”)
        Task<List<PedidoModel>> BuscarPorStatus(StatusPedido status);
    }
}
