using Domain.Interfaces.InterfaceGame;
using Entities.Entities;
using Entities.Entities.Enums;
using Infrastructure.Configuration;
using Infrastructure.Repository.Generics;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Repository.Repositories
{
    public class RepositoryGame : RepositoryGenerics<Game>, IGame
    {

        private readonly DbContextOptions<ContextBase> _optionsbuilder;

        public RepositoryGame()
        {
            _optionsbuilder = new DbContextOptions<ContextBase>();
        }

        public async Task<List<Game>> ListarGames(Expression<Func<Game, bool>> exGame)
        {
            using (var banco = new ContextBase(_optionsbuilder))
            {
                return await banco.Game.Where(exGame).AsNoTracking().ToListAsync();
            }
        }

        public async Task<List<Game>> ListarGamesCarrinhoUsuario(string userId)
        {
            using (var banco = new ContextBase(_optionsbuilder))
            {
                var GamesCarrinhoUsuario = await (from p in banco.Game
                                                     join c in banco.CompraUsuario on p.Id equals c.IdGame
                                                     where c.UserId.Equals(userId) && c.Estado == EnumEstadoCompra.Game_Carrinho
                                                     select new Game
                                                     {
                                                         Id = p.Id,
                                                         Nome = p.Nome,
                                                         Descricao = p.Descricao,
                                                         Observacao = p.Observacao,
                                                         Valor = p.Valor,
                                                         QtdCompra = c.QtdCompra,
                                                         IdGameCarrinho = c.Id,
                                                         Url = p.Url

                                                     }).AsNoTracking().ToListAsync();

                return GamesCarrinhoUsuario;

            }
        }

        public async Task<Game> ObterGameCarrinho(int idGameCarrinho)
        {
            using (var banco = new ContextBase(_optionsbuilder))
            {
                var GamesCarrinhoUsuario = await (from p in banco.Game
                                                     join c in banco.CompraUsuario on p.Id equals c.IdGame
                                                     where c.Id.Equals(idGameCarrinho) && c.Estado == EnumEstadoCompra.Game_Carrinho
                                                     select new Game
                                                     {
                                                         Id = p.Id,
                                                         Nome = p.Nome,
                                                         Descricao = p.Descricao,
                                                         Observacao = p.Observacao,
                                                         Valor = p.Valor,
                                                         QtdCompra = c.QtdCompra,
                                                         IdGameCarrinho = c.Id,
                                                         Url = p.Url
                                                     }).AsNoTracking().FirstOrDefaultAsync();

                return GamesCarrinhoUsuario;

            }
        }


        public async Task<List<Game>> ListarGamesUsuario(string userId)
        {
            using (var banco = new ContextBase(_optionsbuilder))
            {
                return await banco.Game.Where(p => p.UserId == userId).AsNoTracking().ToListAsync();
            }
        }


    }
}
