using Microsoft.EntityFrameworkCore;
using SistemaDeVendas.Data.Map;
using SistemaDeVendas.Model;

namespace SistemaDeVendas.Data
{
    public class VendasDbContext : DbContext
    {
        public VendasDbContext(DbContextOptions<VendasDbContext> options)
        : base(options)
        {
        }

        public DbSet<UsuarioModel> Usuarios { get; set; }
        public DbSet<PedidoModel> Pedidos { get; set; }
        public DbSet<CategoriaModel> Categorias { get; set; }
        public DbSet<PedidoProdutoModel> PedidosProdutos { get; set; }
        public DbSet<ProdutoModel> Produtos { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfiguration(new UsuarioMap());
            modelBuilder.ApplyConfiguration(new PedidoMap());
            modelBuilder.ApplyConfiguration(new CategoriaMap());
            modelBuilder.ApplyConfiguration(new ProdutoMap());


            base.OnModelCreating(modelBuilder);
        }
    }

}
