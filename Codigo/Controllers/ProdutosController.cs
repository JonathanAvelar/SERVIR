using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Servir.Data;
using Servir.Models;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Servir.Controllers
{
    public class ProdutosController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ProdutosController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Produtos - Todos podem ver a lista de produtos
        [AllowAnonymous]
        public IActionResult Index()
        {
            var produtos = _context.Produtos.ToList();
            return View(produtos);
        }

        // GET: Produtos/Details/5 - Todos podem ver detalhes dos produtos
        [AllowAnonymous]
        public IActionResult Details(int id)
        {
            var produto = _context.Produtos.Find(id);
            if (produto == null)
            {
                return NotFound();
            }
            return View(produto);
        }

        // GET: Produtos/Create - Apenas administradores podem criar produtos
        [Authorize(Roles = "Administrador")]
        public IActionResult Create()
        {
            return View();
        }

        // POST: Produtos/Create - Apenas administradores podem criar produtos
        [HttpPost]
        [Authorize(Roles = "Administrador")]
        public IActionResult Create(Produto produto)
        {
            try
            {
                if (produto != null)
                {
                    _context.Produtos.Add(produto);
                    _context.SaveChanges();
                    return RedirectToAction("Index");
                }
                return View(produto);
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = ex.Message;
                return View(produto);
            }
        }

        // GET: Produtos/Edit/5 - Apenas administradores podem editar produtos
        [Authorize(Roles = "Administrador")]
        public IActionResult Edit(int id)
        {
            var produto = _context.Produtos.Find(id);
            if (produto == null)
            {
                return NotFound();
            }
            return View(produto);
        }

        // POST: Produtos/Edit/5 - Apenas administradores podem editar produtos
        [HttpPost]
        [Authorize(Roles = "Administrador")]
        public IActionResult Edit(int id, Produto produto)
        {
            try
            {
                if (id != produto.Id)
                {
                    return NotFound();
                }

                _context.Update(produto);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }
            catch (Exception)
            {
                return View(produto);
            }
        }

        // GET: Produtos/Delete/5 - Apenas administradores podem excluir produtos
        [Authorize(Roles = "Administrador")]
        public IActionResult Delete(int id)
        {
            var produto = _context.Produtos.Find(id);
            if (produto == null)
            {
                return NotFound();
            }
            return View(produto);
        }

        // POST: Produtos/Delete/5 - Apenas administradores podem excluir produtos
        [HttpPost, ActionName("Delete")]
        [Authorize(Roles = "Administrador")]
        public IActionResult DeleteConfirmed(int id)
        {
            var produto = _context.Produtos.Find(id);
            _context.Produtos.Remove(produto);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}
