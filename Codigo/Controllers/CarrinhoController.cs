using Microsoft.AspNetCore.Mvc;
using Servir.Data;
using Servir.Services;
using System;
using Microsoft.AspNetCore.Authorization;

namespace Servir.Controllers
{
    [Authorize] // Apenas usuários autenticados podem acessar o carrinho
    public class CarrinhoController : Controller
    {
        private readonly CarrinhoService _carrinhoService;
        private readonly ApplicationDbContext _context;

        public CarrinhoController(CarrinhoService carrinhoService, ApplicationDbContext context)
        {
            _carrinhoService = carrinhoService;
            _context = context;
        }

        // GET: /Carrinho
        public IActionResult Index()
        {
            var carrinho = _carrinhoService.ObterCarrinho();
            return View(carrinho);
        }

        // POST: /Carrinho/AdicionarItem
        [HttpPost]
        public IActionResult AdicionarItem(int produtoId, int quantidade = 1)
        {
            try
            {
                _carrinhoService.AdicionarItem(produtoId, quantidade);
                return RedirectToAction("Index", "Catalogo");
            }
            catch (Exception ex)
            {
                TempData["Erro"] = $"Erro ao adicionar produto: {ex.Message}";
                return RedirectToAction("Index", "Catalogo");
            }
        }

        // POST: /Carrinho/AtualizarQuantidade
        [HttpPost]
        public IActionResult AtualizarQuantidade(int produtoId, int quantidade)
        {
            _carrinhoService.AtualizarQuantidade(produtoId, quantidade);
            return RedirectToAction("Index");
        }

        // POST: /Carrinho/RemoverItem
        [HttpPost]
        public IActionResult RemoverItem(int produtoId)
        {
            _carrinhoService.RemoverItem(produtoId);
            return RedirectToAction("Index");
        }

        // POST: /Carrinho/LimparCarrinho
        [HttpPost]
        public IActionResult LimparCarrinho()
        {
            _carrinhoService.LimparCarrinho();
            return RedirectToAction("Index");
        }
    }
}