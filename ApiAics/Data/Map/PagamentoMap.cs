using Microsoft.EntityFrameworkCore;
using ApiAics.Models;
using ApiAics.Enums;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ApiAics.Data.Map
{
    public class PagamentoMap : IEntityTypeConfiguration<PagamentoModel>
    {

        public void Configure(EntityTypeBuilder<PagamentoModel> builder)
        {
            // Tabela
            builder.ToTable("Pagamento");

            // Chave primária
            builder.HasKey(p => p.Id);

            // Propriedades
            builder.Property(p => p.Valor).HasColumnType("decimal(18,2)").IsRequired();

            builder.Property(p => p.DataPagamento).IsRequired();

            builder.Property(p => p.Metodo)
                .HasConversion<int>() // converte enum para int no banco
                .IsRequired();

            builder.Property(p => p.Status)
                .HasConversion<int>() // converte enum para int no banco
                .IsRequired();

            // Relacionamento com Pedido (obrigatório)
            builder.HasOne(p => p.Pedido)
                .WithMany() // Se Pedido não tem coleção de pagamentos
                .HasForeignKey(p => p.PedidoId)
                .OnDelete(DeleteBehavior.Cascade); // Deleta pagamento junto com pedido

            // Relacionamento com Usuario (opcional)
            builder.HasOne(p => p.Usuario)
                .WithMany() // Se Usuario não tem coleção de pagamentos
                .HasForeignKey(p => p.UsuarioId)
                .OnDelete(DeleteBehavior.SetNull);
        }
    }
}
