using System.ComponentModel;

namespace ApiAics.Enums
{
    public enum StatusPagamento
    {
        [Description("Pendente")]
        Pendente = 1,
        [Description("Processando")]
        Processando = 2,
        [Description("Pago")]
        Pago = 3,
        [Description("Falhou")]
        Falhou = 4,
        [Description("Estornado")]
        Estornado = 5
    }
}
