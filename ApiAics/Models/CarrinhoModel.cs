namespace ApiAics.Models
{
    public class CarrinhoModel
    {
        public int Id { get; set; }
        public int? UsuarioId { get; set; }
        public UsuarioModel? Usuario { get; set; }
        public ICollection<ProdutoModel> Produtos { get; set; }
        public ICollection<ItemCarrinhoModel> Itens { get; set; }
    }
}
