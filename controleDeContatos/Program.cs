


using controleDeContatos.Data;
using controleDeContatos.Helper;
using controleDeContatos.Repositorio;
using Microsoft.EntityFrameworkCore;

namespace controleDeContatos {
    public class Program {
        public static void Main(string[] args) {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews();
          

            //DB CONNECTION
            builder.Services.AddDbContext<BancoContext>(o => 
            {
                o.UseSqlServer(builder.Configuration.GetConnectionString("DataBase"));
                    
                
            });
            builder.Services.AddSingleton<IHttpContextAccessor, HttpContextAccessor>();

            builder.Services.AddScoped<IContatoRepositorio, ContatoRepositorio>();
            builder.Services.AddScoped<IUsuarioRepositorio, UsuarioRepositorio>();
            builder.Services.AddScoped<ISessao, Sessao>();
            builder.Services.AddScoped<IEmail, Email>();

            builder.Services.AddSession(o => {



                o.Cookie.HttpOnly = true;

                o.Cookie.IsEssential = true;
            });



            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment()) {
                app.UseExceptionHandler("/Home/Error");
            }
            app.UseStaticFiles();

            app.UseRouting();

            app.UseSession();

            app.UseAuthorization();

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Login}/{action=Index}/{id?}");

            app.Run();


           ///habiliatar sesiones
           


        }
    }
}
