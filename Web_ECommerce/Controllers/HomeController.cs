using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Web_ECommerce.Models;
using ApplicationApp.Interfaces; // 1. Namespace da Interface
using Entities.Entities;         // 2. Namespace da Entidade

namespace Web_ECommerce.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        // 3. Declaramos a interface para poder usar os métodos do banco
        private readonly InterfaceGameApp _interfaceGameApp;

        // 4. Injetamos a interface no construtor
        public HomeController(ILogger<HomeController> logger, InterfaceGameApp interfaceGameApp)
        {
            _logger = logger;
            _interfaceGameApp = interfaceGameApp;
        }

        public async Task<IActionResult> Index(string buscarDescricao)
        {
            var listaGames = await _interfaceGameApp.List();

            if (!string.IsNullOrEmpty(buscarDescricao))
            {
                ViewData["FiltroAtual"] = buscarDescricao;

                listaGames = listaGames.Where(g => g.Nome.Contains(buscarDescricao, StringComparison.OrdinalIgnoreCase)
                                                || g.Descricao.Contains(buscarDescricao, StringComparison.OrdinalIgnoreCase))
                                       .ToList();
            }

            return View(listaGames);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

        [HttpGet]
        public async Task<JsonResult> ObterProdutosFiltro(string descricao)
        {
            // Busca todos os games
            var listaGames = await _interfaceGameApp.List();

            if (!string.IsNullOrEmpty(descricao))
            {
                listaGames = listaGames.Where(g => g.Nome.ToUpper().Contains(descricao.ToUpper())
                                                || g.Descricao.ToUpper().Contains(descricao.ToUpper())).ToList();
            }

            return Json(new { listaGames });
        }
    }
}