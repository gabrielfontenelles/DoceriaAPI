using Microsoft.EntityFrameworkCore;
using DoceriaAPI.Models;

namespace DoceriaAPI.Data
{
    public class DoceriaDbContext : DbContext
    {
        public DoceriaDbContext(DbContextOptions<DoceriaDbContext> options) : base(options)
        {
        }

        // DbSets representam as tabelas no banco
        public DbSet<Produto> Produtos { get; set; }
        public DbSet<Venda> Vendas { get; set; }
        public DbSet<ItemVenda> ItensVenda { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configurações específicas das tabelas
            modelBuilder.Entity<Produto>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Nome).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Preco).HasColumnType("decimal(10,2)");
            });

            modelBuilder.Entity<Venda>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.NomeCliente).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Total).HasColumnType("decimal(10,2)");
                entity.Property(e => e.Status).HasMaxLength(20);
                entity.Property(e => e.TipoVenda).HasMaxLength(20);
            });

            modelBuilder.Entity<ItemVenda>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.PrecoUnitario).HasColumnType("decimal(10,2)");
                entity.Property(e => e.Subtotal).HasColumnType("decimal(10,2)");

                // Relacionamentos
                entity.HasOne(e => e.Venda)
                      .WithMany(e => e.ItensVenda)
                      .HasForeignKey(e => e.VendaId)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(e => e.Produto)
                      .WithMany(e => e.ItensVenda)
                      .HasForeignKey(e => e.ProdutoId)
                      .OnDelete(DeleteBehavior.Restrict);
            });
        }
    }
}