using Microsoft.EntityFrameworkCore;
using ApiAics.Models;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ApiAics.Data.Map
{
    public class ItemPedidoMap : IEntityTypeConfiguration<ItemPedidoModel>
    {
        public void Configure(EntityTypeBuilder<ItemPedidoModel> builder)
        {
            // Tabela
            builder.ToTable("ItemPedido");

            // Chave primária
            builder.HasKey(i => i.Id);

            // Propriedades
            builder.Property(i => i.Quantidade)
                .IsRequired();

            builder.Property(i => i.PrecoUnitario)
                .HasColumnType("decimal(18,2)")
                .IsRequired();

            // Relacionamento com Pedido
            builder.HasOne(i => i.Pedido)
                .WithMany(p => p.Itens) // Pedido tem muitos itens
                .HasForeignKey(i => i.PedidoId)
                .OnDelete(DeleteBehavior.Cascade); // Deleta itens quando o pedido é deletado

            // Relacionamento com Produto
            builder.HasOne(i => i.Produto)
                .WithMany() // Produto não precisa de coleção de itens
                .HasForeignKey(i => i.ProdutoId)
                .OnDelete(DeleteBehavior.Restrict); // Não permite deletar produto se tiver itens
        }
    }
}
