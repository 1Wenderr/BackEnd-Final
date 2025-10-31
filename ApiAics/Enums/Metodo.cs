using System.ComponentModel;


namespace ApiAics.Enums
{
    public enum Metodo
    {
        [Description("CartaoCredito")]
        CartaoCredito = 1,
        [Description("CartaoDebito")]
        CartaoDebito = 2,
        [Description("PIX")]
        PIX = 3,
        [Description("Boleto")]
        Boleto = 4
    }
}
