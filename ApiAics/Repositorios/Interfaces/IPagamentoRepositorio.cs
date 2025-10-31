using ApiAics.Models;
using ApiAics.Enums;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ApiAics.Repositorios.Interfaces
{
    public interface IPagamentoRepositorio
    {
        Task<PagamentoModel> Adicionar(PagamentoModel pagamento);
        Task<bool> Apagar(int id);
        Task<PagamentoModel> Atualizar(PagamentoModel pagamento, int id);
        Task<bool> AtualizarStatus(int id, StatusPagamento novoStatus);
        Task<PagamentoModel> BuscarPorId(int id);
        Task<List<PagamentoModel>> BuscarPorPedido(int pedidoId);
        Task<List<PagamentoModel>> BuscarPorUsuario(int usuarioId);
        Task<List<PagamentoModel>> BuscarTodos();
    }
}
