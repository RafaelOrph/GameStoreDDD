using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security;
using System.Security.Permissions;
using System.Threading.Tasks;
using ApplicationApp.Interfaces;
using Entities.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace Web_ECommerce.Controllers
{

    [Authorize]

    public class GamesController : Controller
    {
        public readonly UserManager<ApplicationUser> _userManager;

        public readonly InterfaceGameApp _InterfaceGameApp;

        public readonly InterfaceCompraUsuarioApp _InterfaceCompraUsuarioApp;

        private IWebHostEnvironment _environment;

        public GamesController(InterfaceGameApp InterfaceGameApp, UserManager<ApplicationUser> userManager, InterfaceCompraUsuarioApp InterfaceCompraUsuarioApp, IWebHostEnvironment environment)
        {
            _InterfaceGameApp = InterfaceGameApp;
            _userManager = userManager;
            _InterfaceCompraUsuarioApp = InterfaceCompraUsuarioApp;
            _environment = environment;
        }

        // GET: GamesController
        public async Task<IActionResult> Index()
        {
            var idUsuario = await RetornarIdUsuarioLogado();

            return View(await _InterfaceGameApp.ListarGamesUsuario(idUsuario));
        }

        // GET: GamesController/Details/5
        public async Task<IActionResult> Details(int id)
        {
            return View(await _InterfaceGameApp.GetEntityById(id));
        }

        // GET: GamesController/Create
        public async Task<IActionResult> Create()
        {
            return View();
        }

        // POST: GamesController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Game Game)
        {
            try
            {
                var idUsuario = await RetornarIdUsuarioLogado();

                Game.UserId = idUsuario;

                await _InterfaceGameApp.AddGame(Game);
                if (Game.Notitycoes.Any())
                {
                    foreach (var item in Game.Notitycoes)
                    {
                        ModelState.AddModelError(item.NomePropriedade, item.mensagem);
                    }

                    return View("Create", Game);
                }

                await SalvarImagemGame(Game);

            }
            catch
            {
                return View("Create", Game);
            }

            return RedirectToAction(nameof(Index));

        }

        // GET: GamesController/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            return View(await _InterfaceGameApp.GetEntityById(id));
        }

        // POST: GamesController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Game Game)
        {
            try
            {
                await _InterfaceGameApp.UpdateGame(Game);
                if (Game.Notitycoes.Any())
                {
                    foreach (var item in Game.Notitycoes)
                    {
                        ModelState.AddModelError(item.NomePropriedade, item.mensagem);
                    }

                    ViewBag.Alerta = true;
                    ViewBag.Mensagem = "Verifique, ocorreu algum erro!";

                    return View("Edit", Game);
                }

            }
            catch
            {
                return View("Edit", Game);
            }

            return RedirectToAction(nameof(Index));
        }

        // GET: GamesController/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            return View(await _InterfaceGameApp.GetEntityById(id));
        }

        // POST: GamesController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id, Game Game)
        {
            try
            {
                var GameDeletar = await _InterfaceGameApp.GetEntityById(id);

                await _InterfaceGameApp.Delete(GameDeletar);

                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        private async Task<string> RetornarIdUsuarioLogado()
        {
            var idUsuario = await _userManager.GetUserAsync(User);

            return idUsuario.Id;
        }

        [AllowAnonymous]
        [HttpGet("/api/ListarGamesComEstoque")]
        public async Task<JsonResult> ListarGamesComEstoque(string descricao)
        {
            return Json(await _InterfaceGameApp.ListarGamesComEstoque(descricao));
        }

        public async Task<IActionResult> ListarGamesCarrinhoUsuario()
        {
            var idUsuario = await RetornarIdUsuarioLogado();
            return View(await _InterfaceGameApp.ListarGamesCarrinhoUsuario(idUsuario));

        }



        // GET: GamesController/Delete/5
        public async Task<IActionResult> RemoverCarrinho(int id)
        {
            return View(await _InterfaceGameApp.ObterGameCarrinho(id));
        }

        // POST: GamesController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RemoverCarrinho(int id, Game Game)
        {
            try
            {
                var GameDeletar = await _InterfaceCompraUsuarioApp.GetEntityById(id);

                await _InterfaceCompraUsuarioApp.Delete(GameDeletar);

                return RedirectToAction(nameof(ListarGamesCarrinhoUsuario));
            }
            catch
            {
                return View();
            }
        }



        public async Task SalvarImagemGame(Game GameTela)
        {
            try
            {
                var Game = await _InterfaceGameApp.GetEntityById(GameTela.Id);

                if (GameTela.Imagem != null)
                {
                    var webRoot = _environment.WebRootPath;
                    var permissionSet = new PermissionSet(PermissionState.Unrestricted);
                    var writePermission = new FileIOPermission(FileIOPermissionAccess.Append, string.Concat(webRoot, "/imgGames"));
                    permissionSet.AddPermission(writePermission);

                    var Extension = System.IO.Path.GetExtension(GameTela.Imagem.FileName);

                    var NomeArquivo = string.Concat(Game.Id.ToString(), Extension);

                    var diretorioArquivoSalvar = string.Concat(webRoot, "\\imgGames\\", NomeArquivo);

                    GameTela.Imagem.CopyTo(new FileStream(diretorioArquivoSalvar, FileMode.Create));

                    Game.Url = string.Concat("https://localhost:5001", "/imgGames/", NomeArquivo);

                    await _InterfaceGameApp.UpdateGame(Game);
                }
            }
            catch (Exception erro)
            {
            }

        }


    }
}
