using ApplicationApp.Interfaces;
using Domain.Interfaces.InterfaceCompraUsuario;
using Domain.Interfaces.InterfaceServices;
using Entities.Entities;
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationApp.OpenApp
{
    public class AppCompraUsuario : InterfaceCompraUsuarioApp
    {
        private readonly ICompraUsuario _ICompraUsuario;

        private readonly IServiceCompraUsuario _IServiceCompraUsuario;

        public AppCompraUsuario(ICompraUsuario ICompraUsuario, IServiceCompraUsuario IServiceCompraUsuario)
        {
            _ICompraUsuario = ICompraUsuario;
            _IServiceCompraUsuario = IServiceCompraUsuario;
        }


        public async Task<CompraUsuario> CarrinhoCompras(string userId)
        {
            return await _IServiceCompraUsuario.CarrinhoCompras(userId);
        }

        public async Task<CompraUsuario> GamesComprados(string userId)
        {
            return await _IServiceCompraUsuario.GamesComprados(userId);
        }

        public async Task<bool> ConfirmaCompraCarrinhoUsuario(string userId)
        {
            return await _ICompraUsuario.ConfirmaCompraCarrinhoUsuario(userId);
        }




        public async Task<int> QuantidadeGameCarrinhoUsuario(string userId)
        {
            return await _ICompraUsuario.QuantidadeGameCarrinhoUsuario(userId);
        }


        public async Task Add(CompraUsuario Objeto)
        {
            await _ICompraUsuario.Add(Objeto);
        }

        public async Task Delete(CompraUsuario Objeto)
        {
            await _ICompraUsuario.Delete(Objeto);
        }

        public async Task<CompraUsuario> GetEntityById(int Id)
        {
            return await _ICompraUsuario.GetEntityById(Id);
        }

        public async Task<List<CompraUsuario>> List()
        {
            return await _ICompraUsuario.List();
        }

        public async Task Update(CompraUsuario Objeto)
        {
            await _ICompraUsuario.Update(Objeto);
        }

        public string GerarChaveAcesso()
        {
            return Guid.NewGuid().ToString()[..16].ToUpper();
        }

    }
}
