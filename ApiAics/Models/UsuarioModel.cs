using System.Text.Json.Serialization;

namespace ApiAics.Models
{
    public class UsuarioModel
    {
        public int Id { get; set; }
        public string Nome { get; set; }
        public string Email { get; set; }


        public string Senha { get; set; }


        public string Endereco { get; set; }
        public string CPF { get; set; }
        public string? Telefone { get; set; }


    }
}
