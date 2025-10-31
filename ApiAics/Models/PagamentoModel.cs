using ApiAics.Enums;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ApiAics.Models
{
    public class PagamentoModel
    {
        public int Id { get; set; }
        public decimal Valor { get; set; }
        public DateTime DataPagamento { get; set; }
        public Metodo Metodo { get; set; } // Ex: "Cartão", "Pix", "Boleto"
        public StatusPagamento Status { get; set; } // Ex: "Pendente", "Concluído", "Cancelado"
        public int PedidoId { get; set; }
        public PedidoModel Pedido { get; set; }
        public int? UsuarioId { get; set; }
        public UsuarioModel? Usuario { get; set; }
        public int ProdutoId { get; set; }
        public ProdutoModel Produto { get; set; }
    }
}
