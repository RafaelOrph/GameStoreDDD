using Domain.Interfaces.InterfaceGame;
using Domain.Interfaces.InterfaceServices;
using Entities.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Domain.Services
{
    public class ServiceGame : IServiceGame
    {

        private readonly IGame _IGame;

        public ServiceGame(IGame IGame)
        {
            _IGame = IGame;
        }

        public async Task AddGame(Game Game)
        {
            var validaNome = Game.ValidarPropriedadeString(Game.Nome, "Nome");

            var validaValor = Game.ValidarPropriedadeDecimal(Game.Valor, "Valor");

            var validaQtdEstoque = Game.ValidarPropriedadeInt(Game.QtdEstoque, "QtdEstoque");

            if (validaNome && validaValor && validaQtdEstoque)
            {
                Game.Estado = true;
                await _IGame.Add(Game);
            }
        }

        public async Task<List<Game>> ListarGamesComEstoque(string descricao)
        {
            if (string.IsNullOrWhiteSpace(descricao))
                return await _IGame.ListarGames(p => p.QtdEstoque > 0);
            else
            {
                return await _IGame.ListarGames(p => p.QtdEstoque > 0
                && p.Nome.ToUpper().Contains(descricao.ToUpper()));
            }
        }

        public async Task UpdateGame(Game Game)
        {
            var validaNome = Game.ValidarPropriedadeString(Game.Nome, "Nome");

            var validaValor = Game.ValidarPropriedadeDecimal(Game.Valor, "Valor");

            var validaQtdEstoque = Game.ValidarPropriedadeInt(Game.QtdEstoque, "QtdEstoque");

            if (validaNome && validaValor && validaQtdEstoque)
            {
                await _IGame.Update(Game);
            }
        }
    }
}
