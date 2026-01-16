using Entities.Entities;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationApp.Interfaces
{
    public interface InterfaceGameApp : InterfaceGenericaApp<Game>
    {
        Task AddGame(Game Game);
        Task UpdateGame(Game Game);

        Task<List<Game>> ListarGamesUsuario(string userId);

        Task<List<Game>> ListarGamesComEstoque(string descricao);

        Task<List<Game>> ListarGamesCarrinhoUsuario(string userId);

        Task<Game> ObterGameCarrinho(int idGameCarrinho);
    }
}
