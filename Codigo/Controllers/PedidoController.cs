using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Servir.Data;
using Servir.Models;
using Servir.Services;
using Servir.ViewModels; // Este using é para o CarrinhoViewModel
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace Servir.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class PedidoController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly CarrinhoService _carrinhoService;

        public PedidoController(ApplicationDbContext context, CarrinhoService carrinhoService)
        {
            _context = context;
            _carrinhoService = carrinhoService;
        }

        [HttpPost("finalizar")]
        public async Task<IActionResult> FinalizarPedido([FromBody] FinalizarPedidoDto dadosDoFrontend)
        {
            var usuarioIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!int.TryParse(usuarioIdString, out var usuarioId))
            {
                return Unauthorized("Não foi possível identificar o usuário.");
            }

            var carrinho = _carrinhoService.ObterCarrinho();
            var itensDoCarrinho = carrinho.Itens;

            if (itensDoCarrinho == null || !itensDoCarrinho.Any())
            {
                return BadRequest(new { message = "Seu carrinho está vazio." });
            }

            decimal valorTotalCalculado = itensDoCarrinho.Sum(item => item.Subtotal);

            var novoPedido = new Pedido
            {
                UsuarioId = usuarioId,
                DataPedido = DateTime.Now,
                StatusPedido = "Recebido",
                ValorTotal = valorTotalCalculado,
                EnderecoEntrega = dadosDoFrontend.EnderecoEntrega,
                FormaPagamento = dadosDoFrontend.FormaPagamento
            };

            novoPedido.Itens = itensDoCarrinho.Select(carrinhoItem => new ItemPedido
            {
                ProdutoId = carrinhoItem.ProdutoId,
                NomeProduto = carrinhoItem.Nome,
                Quantidade = carrinhoItem.Quantidade,
                PrecoUnitario = carrinhoItem.Preco
            }).ToList();

            await _context.Pedidos.AddAsync(novoPedido);
            await _context.SaveChangesAsync();

            _carrinhoService.LimparCarrinho();

            return Ok(new
            {
                message = "Pedido finalizado com sucesso!",
                pedidoId = novoPedido.Id
            });
        }
    }
}