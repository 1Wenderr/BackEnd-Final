using System.Text.Json.Serialization;

namespace ApiAics.Models
{
    public class CategoriaModel
    {
        public int Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public string Descricao { get; set; } = string.Empty;

        [JsonIgnore] // evita loop infinito
        public List<ProdutoModel>? Produtos { get; set; } = new List<ProdutoModel>();
    }
}
