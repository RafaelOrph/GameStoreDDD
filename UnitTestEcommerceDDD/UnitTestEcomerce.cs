using Domain.Interfaces.InterfaceGame;
using Domain.Interfaces.InterfaceServices;
using Domain.Services;
using Entities.Entities;
using Infrastructure.Repository.Repositories;
using Microsoft.EntityFrameworkCore.Internal;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace UnitTestEcommerceDDD
{
    [TestClass]
    public class UnitTestEcomerce
    {
        [TestMethod]
        public async Task AddGameComSucesso()
        {
            try
            {
                IGame _IGame = new RepositoryGame();
                IServiceGame _IServiceGame = new ServiceGame(_IGame);
                var Game = new Game
                {
                    Descricao = string.Concat("Descrição Test TDD", DateTime.Now.ToString()),
                    QtdEstoque = 10,
                    Nome = string.Concat("Nome Test TDD", DateTime.Now.ToString()),
                    Valor = 20,
                    UserId = "c5fe6ba9-8f82-4881-84c5-c3b6a8732edb"
                };
                await _IServiceGame.AddGame(Game);

                Assert.IsFalse(Game.Notitycoes.Any());
            }
            catch (Exception)
            {

                Assert.Fail();
            }
        }

        [TestMethod]
        public async Task AddGameComValidacaoCampoObrigatorio()
        {
            try
            {
                IGame _IGame = new RepositoryGame();
                IServiceGame _IServiceGame = new ServiceGame(_IGame);
                var Game = new Game
                {

                };
                await _IServiceGame.AddGame(Game);

                Assert.IsTrue(Game.Notitycoes.Any());
            }
            catch (Exception)
            {

                Assert.Fail();
            }
        }

        [TestMethod]
        public async Task ListarGamesUsuario()
        {

            try
            {
                IGame _IGame = new RepositoryGame();

                var listaGames = await _IGame.ListarGamesUsuario("c5fe6ba9-8f82-4881-84c5-c3b6a8732edb");

                Assert.IsTrue(listaGames.Any());
            }
            catch (Exception)
            {

                Assert.Fail();
            }
        }

        [TestMethod]
        public async Task GetEntityById()
        {
            try
            {
                IGame _IGame = new RepositoryGame();
                var listaGames = await _IGame.ListarGamesUsuario("c5fe6ba9-8f82-4881-84c5-c3b6a8732edb");
                var Game = await _IGame.GetEntityById(listaGames.LastOrDefault().Id);

                Assert.IsTrue(Game != null);
            }
            catch (Exception)
            {

                Assert.Fail();
            }
        }

        [TestMethod]
        public async Task Delete()
        {
            try
            {
                IGame _IGame = new RepositoryGame();
                var listaGames = await _IGame.ListarGamesUsuario("c5fe6ba9-8f82-4881-84c5-c3b6a8732edb");
                var ultimoGame = listaGames.LastOrDefault();
                await _IGame.Delete(ultimoGame);
                Assert.IsTrue(true);
            }
            catch (Exception)
            {
                Assert.Fail();
            }
        }


    }
}
