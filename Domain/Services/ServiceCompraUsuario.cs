using Domain.Interfaces.InterfaceCompraUsuario;
using Domain.Interfaces.InterfaceServices;
using Entities.Entities;
using Entities.Entities.Enums;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Services
{
    public class ServiceCompraUsuario : IServiceCompraUsuario
    {
        private readonly ICompraUsuario _ICompraUsuario;
        public ServiceCompraUsuario(ICompraUsuario ICompraUsuario)
        {
            _ICompraUsuario = ICompraUsuario;
        }

        public async Task<CompraUsuario> CarrinhoCompras(string userId)
        {
            return await _ICompraUsuario.GamesCompradosPorEstado(userId, EnumEstadoCompra.Game_Carrinho);
        }

        public async Task<CompraUsuario> GamesComprados(string userId)
        {
            return await _ICompraUsuario.GamesCompradosPorEstado(userId, EnumEstadoCompra.Game_Comprado);
        }


    }
}
