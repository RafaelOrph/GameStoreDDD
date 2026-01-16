using ApplicationApp.Interfaces;
using Domain.Interfaces.InterfaceGame;
using Domain.Interfaces.InterfaceServices;
using Entities.Entities;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationApp.OpenApp
{
    public class AppGame : InterfaceGameApp
    {
        IGame _IGame;
        IServiceGame _IServiceGame;
        public AppGame(IGame IGame, IServiceGame IServiceGame)
        {
            _IGame = IGame;
            _IServiceGame = IServiceGame;
        }


        public async Task<List<Game>> ListarGamesCarrinhoUsuario(string userId)
        {
            return await _IGame.ListarGamesCarrinhoUsuario(userId);
        }

        public async Task<Game> ObterGameCarrinho(int idGameCarrinho)
        {
            return await _IGame.ObterGameCarrinho(idGameCarrinho);
        }



        public async Task AddGame(Game Game)
        {
            await _IServiceGame.AddGame(Game);
        }
        public async Task UpdateGame(Game Game)
        {
            await _IServiceGame.UpdateGame(Game);
        }

        public async Task<List<Game>> ListarGamesUsuario(string userId)
        {
            return await _IGame.ListarGamesUsuario(userId);
        }


        public async Task Add(Game Objeto)
        {
            await _IGame.Add(Objeto);
        }
        public async Task Delete(Game Objeto)
        {
            await _IGame.Delete(Objeto);
        }
        public async Task<Game> GetEntityById(int Id)
        {
            return await _IGame.GetEntityById(Id);
        }

        public async Task<List<Game>> List()
        {
            return await _IGame.List();
        }

        public async Task Update(Game Objeto)
        {
            await _IGame.Update(Objeto);
        }

        public async Task<List<Game>> ListarGamesComEstoque(string descricao)
        {
            return await _IServiceGame.ListarGamesComEstoque(descricao);
        }


    }
}
