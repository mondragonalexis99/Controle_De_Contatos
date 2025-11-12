using controleDeContatos.Data.Map;
using controleDeContatos.Models;
using Microsoft.EntityFrameworkCore;

namespace controleDeContatos.Data {
    public class BancoContext : DbContext {
        public BancoContext(DbContextOptions<BancoContext> options) : 
            base(options)        
        {

        }
        public DbSet<ContatoModel> Contatos { get; set; }

        public DbSet<UsuarioModel>? Usuarios { get; set; }


        //metodo

        protected override void OnModelCreating(ModelBuilder modelBuilder) {

            modelBuilder.ApplyConfiguration(new ContatoMap());
            base.OnModelCreating(modelBuilder);
        }
    }
}
 