using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Servir.Data;
using Servir.Models;

namespace Servir.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly ApplicationDbContext _context;

        public HomeController(ILogger<HomeController> logger, ApplicationDbContext context)
        {
            _logger = logger;
            _context = context;
        }

        public async Task<IActionResult> Index(string categoria)
        {
            // Buscar todos os produtos disponíveis
            var query = _context.Produtos.Where(p => p.Disponivel);

            // Filtrar por categoria se especificada
            if (!string.IsNullOrEmpty(categoria))
            {
                query = query.Where(p => p.Categoria == categoria);
            }

            // Buscar produtos e categorias distintas para o filtro
            var produtos = await query.ToListAsync();
            var categorias = await _context.Produtos
                                  .Where(p => p.Disponivel)
                                  .Select(p => p.Categoria)
                                  .Distinct()
                                  .ToListAsync();

            // Criar o modelo para a view
            var viewModel = new CatalogoViewModel
            {
                Produtos = produtos,
                Categorias = categorias,
                CategoriaAtual = categoria
            };

            return View(viewModel);
        }

        public async Task<IActionResult> Detalhes(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var produto = await _context.Produtos
                .FirstOrDefaultAsync(m => m.Id == id && m.Disponivel);

            if (produto == null)
            {
                return NotFound();
            }

            return View(produto);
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
    }
}