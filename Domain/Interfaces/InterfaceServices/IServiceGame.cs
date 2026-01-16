using Entities.Entities;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Interfaces.InterfaceServices
{
    public interface IServiceGame
    {
        Task AddGame(Game game);
        Task UpdateGame(Game game);

        Task<List<Game>> ListarGamesComEstoque(string descricao);
    }
}
