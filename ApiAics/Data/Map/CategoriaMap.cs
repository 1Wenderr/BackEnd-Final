using Microsoft.EntityFrameworkCore;
using ApiAics.Models;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ApiAics.Data.Map
{
    public class CategoriaMap : IEntityTypeConfiguration<CategoriaModel>
    {
        public void Configure(EntityTypeBuilder<CategoriaModel> builder)
        {
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Nome).IsRequired().HasMaxLength(100);
            builder.Property(x => x.Descricao).IsRequired().HasMaxLength(10000);

            // Relação um-para-muitos com Produto
            builder.HasMany(c => c.Produtos)
                .WithOne(p => p.Categoria) // cada produto tem uma categoria
                .HasForeignKey(p => p.CategoriaId)
                .OnDelete(DeleteBehavior.Restrict); // evita deletar categoria se houver produtos
        }
    }  
}

