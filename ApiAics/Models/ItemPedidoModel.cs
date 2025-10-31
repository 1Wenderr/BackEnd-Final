namespace ApiAics.Models
{
    public class ItemPedidoModel
    {
        public int Id { get; set; }

        // Relacionamento com Pedido
        public int PedidoId { get; set; }
        public PedidoModel Pedido { get; set; }

        // Relacionamento com Produto
        public int ProdutoId { get; set; }
        public ProdutoModel Produto { get; set; }

        // Dados do item
        public int Quantidade { get; set; }
        public decimal PrecoUnitario { get; set; }

        // Calculado
        public decimal Subtotal => Quantidade * PrecoUnitario;
    }
}
