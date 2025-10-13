using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Servir.Data;
using Servir.Models;
using Servir.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;

namespace Servir.Services
{
    public class CarrinhoService
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ApplicationDbContext _context;

        public CarrinhoService(IHttpContextAccessor httpContextAccessor, ApplicationDbContext context)
        {
            _httpContextAccessor = httpContextAccessor;
            _context = context;
        }

        
        public CarrinhoViewModel ObterCarrinho()
        {
            
            var session = _httpContextAccessor.HttpContext.Session;
            var carrinhoJson = session.GetString("Carrinho");

            List<CarrinhoItem> itens;

            
            if (string.IsNullOrEmpty(carrinhoJson))
            {
                itens = new List<CarrinhoItem>();
            }
            else
            {
                
                itens = JsonSerializer.Deserialize<List<CarrinhoItem>>(carrinhoJson);
            }

            
            var viewModel = new CarrinhoViewModel();

            
            foreach (var item in itens)
            {
                var produto = _context.Produtos.Find(item.ProdutoId);
                if (produto != null)
                {
                    viewModel.Itens.Add(new CarrinhoItemViewModel
                    {
                        ProdutoId = produto.Id,
                        Nome = produto.Nome,
                        Preco = produto.Preco,
                        Quantidade = item.Quantidade,
                        ImagemUrl = produto.ImagemUrl
                    });
                }
            }

            return viewModel;
        }

        
        public void AdicionarItem(int produtoId, int quantidade)
        {
            
            var produto = _context.Produtos.Find(produtoId);
            if (produto == null)
            {
                throw new Exception("Produto não encontrado");
            }

            
            var session = _httpContextAccessor.HttpContext.Session;
            var carrinhoJson = session.GetString("Carrinho");

            List<CarrinhoItem> itens;

            
            if (string.IsNullOrEmpty(carrinhoJson))
            {
                itens = new List<CarrinhoItem>();
            }
            else
            {
                
                itens = JsonSerializer.Deserialize<List<CarrinhoItem>>(carrinhoJson);
            }

            
            var itemExistente = itens.FirstOrDefault(i => i.ProdutoId == produtoId);

            if (itemExistente != null)
            {
                // Se já existe, atualiza a quantidade
                itemExistente.Quantidade += quantidade;
            }
            else
            {
                
                itens.Add(new CarrinhoItem
                {
                    ProdutoId = produtoId,
                    Quantidade = quantidade
                });
            }

            
            session.SetString("Carrinho", JsonSerializer.Serialize(itens));
        }

                public void AtualizarQuantidade(int produtoId, int quantidade)
        {
            if (quantidade <= 0)
            {
                RemoverItem(produtoId);
                return;
            }

            var session = _httpContextAccessor.HttpContext.Session;
            var carrinhoJson = session.GetString("Carrinho");

            if (string.IsNullOrEmpty(carrinhoJson))
            {
                return;
            }

            var itens = JsonSerializer.Deserialize<List<CarrinhoItem>>(carrinhoJson);
            var item = itens.FirstOrDefault(i => i.ProdutoId == produtoId);

            if (item != null)
            {
                item.Quantidade = quantidade;
                session.SetString("Carrinho", JsonSerializer.Serialize(itens));
            }
        }

        
        public void RemoverItem(int produtoId)
        {
            var session = _httpContextAccessor.HttpContext.Session;
            var carrinhoJson = session.GetString("Carrinho");

            if (string.IsNullOrEmpty(carrinhoJson))
            {
                return;
            }

            var itens = JsonSerializer.Deserialize<List<CarrinhoItem>>(carrinhoJson);
            var item = itens.FirstOrDefault(i => i.ProdutoId == produtoId);

            if (item != null)
            {
                itens.Remove(item);
                session.SetString("Carrinho", JsonSerializer.Serialize(itens));
            }
        }

        // Limpar o carrinho
        public void LimparCarrinho()
        {
            _httpContextAccessor.HttpContext.Session.Remove("Carrinho");
        }
    }

    
    public class CarrinhoItem
    {
        public int ProdutoId { get; set; }
        public int Quantidade { get; set; }
    }
}
