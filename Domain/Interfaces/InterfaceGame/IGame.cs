using Domain.Interfaces.Generics;
using Entities.Entities;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Interfaces.InterfaceGame
{
    public interface IGame : IGeneric<Game>
    {
        Task<List<Game>> ListarGamesUsuario(string userId);

        Task<List<Game>> ListarGames(Expression<Func<Game, bool>> exGame);

        Task<List<Game>> ListarGamesCarrinhoUsuario(string userId);

        Task<Game> ObterGameCarrinho(int idGameCarrinho);
    }
}
