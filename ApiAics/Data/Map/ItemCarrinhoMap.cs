using Microsoft.EntityFrameworkCore;
using ApiAics.Models;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ApiAics.Data.Map
{
    public class ItemCarrinhoMap : IEntityTypeConfiguration<ItemCarrinhoModel>
    {
        public void Configure(EntityTypeBuilder<ItemCarrinhoModel> builder)
        {
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Quantidade).IsRequired();

            builder.Property(x => x.PrecoUnitario)
                .HasColumnType("decimal(18,2)")
                .IsRequired();

            // Relação com Produto
            builder.HasOne(x => x.Produto)
                .WithMany()
                .HasForeignKey(x => x.ProdutoId)
                .OnDelete(DeleteBehavior.Restrict);

            // Relação com Carrinho
            builder.HasOne(x => x.Carrinho)
                .WithMany(c => c.Itens)
                .HasForeignKey(x => x.CarrinhoId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.ToTable("ItemCarrinho");

        }
    }
}

