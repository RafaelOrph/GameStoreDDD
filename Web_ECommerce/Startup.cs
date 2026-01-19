using ApplicationApp.Interfaces;
using ApplicationApp.OpenApp;
using Domain.Interfaces.Generics;
using Domain.Interfaces.InterfaceCompraUsuario;
using Domain.Interfaces.InterfaceGame;
using Domain.Interfaces.InterfaceServices;
using Domain.Services;
using Entities.Entities;
using Infrastructure.Configuration;
using Infrastructure.Repository.Generics;
using Infrastructure.Repository.Repositories;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace Web_ECommerce
{
    public class Startup
    {
        public Startup(IConfiguration configuration)
        {
            Configuration = configuration;
        }

        public IConfiguration Configuration { get; }

        public void ConfigureServices(IServiceCollection services)
        {
            services.AddDbContext<ContextBase>(options =>
                options.UseSqlServer(
                    Configuration.GetConnectionString("DefaultConnection")));

            services.AddDefaultIdentity<ApplicationUser>(options =>
            {
                options.SignIn.RequireConfirmedAccount = true;
                options.Password.RequireNonAlphanumeric = false;
            })
            .AddEntityFrameworkStores<ContextBase>()
            .AddClaimsPrincipalFactory<Data.MyUserClaimsFactory>();

            services.AddControllersWithViews();
            services.AddRazorPages();

            // --- CORREÇÃO AQUI: MUDANÇA DE SINGLETON PARA SCOPED ---

            // INTERFACE E REPOSITORIO
            // Use Scoped pois dependem do DbContext
            services.AddScoped(typeof(IGeneric<>), typeof(RepositoryGenerics<>));
            services.AddScoped<IGame, RepositoryGame>();
            services.AddScoped<ICompraUsuario, RepositoryCompraUsuario>();

            // INTERFACE APLICAÇÃO
            // Use Scoped pois dependem dos Repositórios
            services.AddScoped<InterfaceGameApp, AppGame>();
            services.AddScoped<InterfaceCompraUsuarioApp, AppCompraUsuario>();

            // SERVIÇO DOMINIO
            // Use Scoped pois dependem das Interfaces de Domínio/Repositório
            services.AddScoped<IServiceGame, ServiceGame>();
            services.AddScoped<IServiceCompraUsuario, ServiceCompraUsuario>();
        }

        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
                app.UseDatabaseErrorPage();
            }
            else
            {
                app.UseExceptionHandler("/Home/Error");
                app.UseHsts();
            }
            app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.UseRouting();

            app.UseAuthentication();
            app.UseAuthorization();

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllerRoute(
                    name: "default",
                    pattern: "{controller=Home}/{action=Index}/{id?}");
                endpoints.MapRazorPages();
            });
        }
    }
}