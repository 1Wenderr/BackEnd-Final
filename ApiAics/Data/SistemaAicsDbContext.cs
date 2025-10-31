using ApiAics.Models;
using Microsoft.EntityFrameworkCore;
using ApiAics.Data.Map;

namespace ApiAics.Data
{
    public class SistemaAicsDbContext : DbContext
    {
        public SistemaAicsDbContext(DbContextOptions<SistemaAicsDbContext> options) : base(options)
        {
        }

        public DbSet<UsuarioModel> Usuarios { get; set; }
        public DbSet<ProdutoModel> Produto { get; set; }
        public DbSet<CategoriaModel> Categoria { get; set; }
        public DbSet<CarrinhoModel> Carrinho { get; set; }
        public DbSet<ItemCarrinhoModel> ItemCarrinho { get; set; }
        public DbSet<PedidoModel> Pedido { get; set; }
        public DbSet<ItemPedidoModel> ItemPedido { get; set; }
        public DbSet<PagamentoModel> Pagamento { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfiguration(new UsuarioMap());
            modelBuilder.ApplyConfiguration(new ProdutoMap());
            modelBuilder.ApplyConfiguration(new CategoriaMap());
            modelBuilder.ApplyConfiguration(new CarrinhoMap());
            modelBuilder.ApplyConfiguration(new ItemCarrinhoMap());
            modelBuilder.ApplyConfiguration(new PedidoMap());
            modelBuilder.ApplyConfiguration(new ItemPedidoMap());
            modelBuilder.ApplyConfiguration(new PagamentoMap());

            base.OnModelCreating(modelBuilder);
        }
    }
}
