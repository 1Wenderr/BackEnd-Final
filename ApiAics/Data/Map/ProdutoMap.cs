using Microsoft.EntityFrameworkCore;
using ApiAics.Models;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ApiAics.Data.Map
{
    public class ProdutoMap : IEntityTypeConfiguration<ProdutoModel>
    {
        public void Configure(EntityTypeBuilder<ProdutoModel> builder)
        {
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Nome).IsRequired().HasMaxLength(255);
            builder.Property(x => x.Descricao).HasMaxLength(500);
            builder.Property(x => x.Preco).HasColumnType("decimal(10,2)").IsRequired();
            builder.Property(x => x.Estoque).IsRequired();
            builder.Property(x => x.ImagemUrl).HasMaxLength(10000);

            // Relação com Categoria
            builder.HasOne(p => p.Categoria)
                .WithMany() // se Categoria tiver uma lista de Produtos, colocar .WithMany(c => c.Produtos)
                .HasForeignKey(p => p.CategoriaId)
                .OnDelete(DeleteBehavior.Restrict); // evita deletar categoria se houver produtos

            // Relação com Usuario (opcional)
            builder.HasOne(p => p.Usuario)
                .WithMany() // se Usuario tiver lista de Produtos, colocar .WithMany(u => u.Produtos)
                .HasForeignKey("UsuarioId") // FK que vai no banco
                .IsRequired(false) // opcional
                .OnDelete(DeleteBehavior.SetNull);

            
        }
    }
}
