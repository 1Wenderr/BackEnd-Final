using Microsoft.EntityFrameworkCore;
using ApiAics.Models;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ApiAics.Data.Map
{
    public class CarrinhoMap : IEntityTypeConfiguration<CarrinhoModel>
    {
        public void Configure(EntityTypeBuilder<CarrinhoModel> builder)
        {
            builder.HasKey(x => x.Id);

            // Relação com Usuario (opcional)
            builder.HasOne(c => c.Usuario)
                .WithMany()
                .HasForeignKey(c => c.UsuarioId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.SetNull);

           

            // Relação muitos-para-muitos simplificada com Produtos
            builder.HasMany(c => c.Produtos)
                .WithMany() // se Produto tiver coleção de carrinhos, colocar .WithMany(p => p.Carrinhos)
                .UsingEntity(j => j.ToTable("CarrinhoProdutos")); // tabela intermediária

            // Relação um-para-muitos com Itens do carrinho
            builder.HasMany(c => c.Itens)
                .WithOne(i => i.Carrinho) // cada item pertence a um carrinho
                .HasForeignKey(i => i.CarrinhoId)
                .OnDelete(DeleteBehavior.Cascade); // deleta itens se carrinho for deletado
        }
    }
}
