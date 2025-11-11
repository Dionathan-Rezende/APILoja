using APILoja.Domain;
using Loja.API.Domain;
using Microsoft.EntityFrameworkCore;

namespace Loja.API.Infrastructure
{
    public class PedidoContext : DbContext
    {
        public PedidoContext(DbContextOptions<PedidoContext> options) : base(options) { }

        public DbSet<Pedido> Pedidos { get; set; }
        public DbSet<Produto> Produtos { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Pedido>(p =>
            {
          
                p.OwnsMany(p => p.Itens, item =>
                {
                    item.WithOwner().HasForeignKey("PedidoId");
                    item.Property<int>("Id");
                    item.HasKey("Id");
                });
            });

       
            modelBuilder.Entity<Produto>().HasData(
                new Produto(1, "Laptop Gamer", 5000.00m),
                new Produto(2, "Mouse Sem Fio", 150.00m),
                new Produto(3, "Teclado Mecânico", 350.00m),
                new Produto(4, "Monitor", 1200.00m)
            );
        }
    }
}