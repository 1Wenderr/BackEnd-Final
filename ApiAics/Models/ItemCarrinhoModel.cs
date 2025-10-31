namespace ApiAics.Models
{
    public class ItemCarrinhoModel
    {
        public int Id { get; set; }
        public int CarrinhoId { get; set; }
        public CarrinhoModel Carrinho { get; set; }
        public int ProdutoId { get; set; }
        public ProdutoModel Produto { get; set; }
        public int Quantidade { get; set; }
        public decimal PrecoUnitario { get; set; }
        public decimal Subtotal => Quantidade * PrecoUnitario;
    }
}
