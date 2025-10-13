using Servir.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;




namespace Servir.Data
{
    public class ApplicationDbContext : IdentityDbContext

    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
             : base(options)
        {
        }

 
        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<Produto> Produtos { get; set; }    
        public DbSet<Complemento> Complementos { get; set; }
        public DbSet<Pedido> Pedidos { get; set; }
        public DbSet<ItemPedido> ItensPedido { get; set; }
        public DbSet<ComplementoItem> ComplementosItem { get; set; }
        public DbSet<Avaliacao> Avaliacoes { get; set; }
        public DbSet<Favorito> Favoritos { get; set; }

        
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            {
                base.OnModelCreating(modelBuilder); // Mantenha esta linha!

                // Adicione esta configuração aqui:
                modelBuilder.Entity<Avaliacao>()
                    .HasOne(a => a.Usuario) // Uma Avaliacao tem um Usuario
                    .WithMany(u => u.Avaliaçoes) // Um Usuario tem muitas Avaliacoes
                    .HasForeignKey(a => a.UsuarioId) // A chave estrangeira é UsuarioId em Avaliacao
                    .OnDelete(DeleteBehavior.Restrict); // ISSO EVITA A EXCLUSÃO EM CASCATA PROBLEMÁTICA

                // Se o erro persistir ou mudar para a relação entre Pedido e Usuario, adicione também:
                modelBuilder.Entity<Pedido>()
                    .HasOne(p => p.Usuario)
                    .WithMany(u => u.Pedidos)
                    .HasForeignKey(p => p.UsuarioId)
                    .OnDelete(DeleteBehavior.Restrict);
            }
            }
    }
}