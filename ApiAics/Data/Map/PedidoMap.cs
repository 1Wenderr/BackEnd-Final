using Microsoft.EntityFrameworkCore;
using ApiAics.Models;
using ApiAics.Enums;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ApiAics.Data.Map
{
    public class PedidoMap : IEntityTypeConfiguration<PedidoModel>
    {
        public void Configure(EntityTypeBuilder<PedidoModel> builder)
        {
            // Tabela
            builder.ToTable("Pedido");

            // Chave primária
            builder.HasKey(p => p.Id);

            // Propriedades
            builder.Property(p => p.DataPedido)
                .IsRequired();

            builder.Property(p => p.ValorTotal)
                .HasColumnType("decimal(18,2)")
                .IsRequired();

            builder.Property(p => p.Status)
                .HasConversion<int>() // converte enum para int no banco
                .IsRequired();

            // Relacionamento com Usuario (opcional)
            builder.HasOne(p => p.Usuario)
                .WithMany() // Se Usuario não tem coleção de pedidos
                .HasForeignKey(p => p.UsuarioId)
                .OnDelete(DeleteBehavior.SetNull);

            

            // Relacionamento com Itens do pedido
            builder.HasMany(p => p.Itens)
                .WithOne(i => i.Pedido)
                .HasForeignKey(i => i.PedidoId)
                .OnDelete(DeleteBehavior.Cascade); // Deleta itens junto com pedido
        }
    }
}

