using Domain.Interfaces.InterfaceCompraUsuario;
using Entities.Entities;
using Entities.Entities.Enums;
using Infrastructure.Configuration;
using Infrastructure.Repository.Generics;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

using System.Linq;

namespace Infrastructure.Repository.Repositories
{
    public class RepositoryCompraUsuario : RepositoryGenerics<CompraUsuario>, ICompraUsuario
    {

        private readonly DbContextOptions<ContextBase> _optionsbuilder;

        public RepositoryCompraUsuario()
        {
            _optionsbuilder = new DbContextOptions<ContextBase>();
        }

        public async Task<bool> ConfirmaCompraCarrinhoUsuario(string userId)
        {
            try
            {
                using (var banco = new ContextBase(_optionsbuilder))
                {
                    var compraUsuario = new CompraUsuario();
                    compraUsuario.ListaGames = new List<Game>();

                    var GamesCarrinhoUsuario = await (from p in banco.Game
                                                         join c in banco.CompraUsuario on p.Id equals c.IdGame
                                                         where c.UserId.Equals(userId) && c.Estado == EnumEstadoCompra.Game_Carrinho
                                                         select c).AsNoTracking().ToListAsync();

                    GamesCarrinhoUsuario.ForEach(p =>
                    {
                        p.Estado = EnumEstadoCompra.Game_Comprado;
                    });

                    banco.UpdateRange(GamesCarrinhoUsuario);
                    await banco.SaveChangesAsync();

                    return true;
                }
            }
            catch (Exception erro)
            {
                return false;
            }

        }

        public async Task<CompraUsuario> GamesCompradosPorEstado(string userId, EnumEstadoCompra estado)
        {
            using (var banco = new ContextBase(_optionsbuilder))
            {
                var compraUsuario = new CompraUsuario();
                compraUsuario.ListaGames = new List<Game>();

                var GamesCarrinhoUsuario = await (from p in banco.Game
                                                     join c in banco.CompraUsuario on p.Id equals c.IdGame
                                                     where c.UserId.Equals(userId) && c.Estado == estado
                                                     select new Game
                                                     {
                                                         Id = p.Id,
                                                         Nome = p.Nome,
                                                         Descricao = p.Descricao,
                                                         Observacao = p.Observacao,
                                                         Valor = p.Valor,
                                                         QtdCompra = c.QtdCompra,
                                                         IdGameCarrinho = c.Id,
                                                         Url = p.Url,
                                                     }).AsNoTracking().ToListAsync();


                compraUsuario.ListaGames = GamesCarrinhoUsuario;
                compraUsuario.ApplicationUser = await banco.ApplicationUser.FirstOrDefaultAsync(u => u.Id.Equals(userId));
                compraUsuario.QuantidadeGames = GamesCarrinhoUsuario.Count();
                compraUsuario.EnderecoCompleto = string.Concat(compraUsuario.ApplicationUser.Endereco, " - ", compraUsuario.ApplicationUser.ComplementoEndereco, " - CEP: ", compraUsuario.ApplicationUser.CEP);
                compraUsuario.ValorTotal = GamesCarrinhoUsuario.Sum(v => v.Valor);
                compraUsuario.Estado = estado;
                return compraUsuario;


            }
        }

        public async Task<int> QuantidadeGameCarrinhoUsuario(string userId)
        {
            using (var banco = new ContextBase(_optionsbuilder))
            {
                return await banco.CompraUsuario.CountAsync(c => c.UserId.Equals(userId) && c.Estado == EnumEstadoCompra.Game_Carrinho);
            }
        }
    }
}
