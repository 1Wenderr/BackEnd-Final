using ApiAics.Enums;

namespace ApiAics.Models
{
    public class PedidoModel
    {
        public int Id { get; set; }
        public int? UsuarioId { get; set; }
        public UsuarioModel Usuario { get; set; }
        public DateTime DataPedido { get; set; } = DateTime.Now;
        public decimal ValorTotal { get; set; }
        public StatusPedido Status { get; set; } 
        public ICollection<ItemPedidoModel> Itens { get; set; }
    }
}
