namespace ApiAics.Models
{
    public class ProdutoModel
    {
        public int Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public string Descricao { get; set; } = string.Empty;
        public decimal Preco { get; set; }
        public int Estoque { get; set; }
        public string ImagemUrl { get; set; } = string.Empty;
        public int? CategoriaId { get; set; }
        public CategoriaModel? Categoria { get; set; }
        public UsuarioModel? Usuario { get; internal set; }
    }
}
