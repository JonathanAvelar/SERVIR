using System.Collections.Generic;
using System.Linq;

namespace Servir.ViewModels // <- A linha mais importante é esta
{
    public class CarrinhoViewModel
    {
        public List<CarrinhoItemViewModel> Itens { get; set; } = new List<CarrinhoItemViewModel>();
        public decimal Total => Itens.Sum(item => item.Subtotal);
        public int QuantidadeTotal => Itens.Sum(item => item.Quantidade);
    }

    public class CarrinhoItemViewModel
    {
        public int ProdutoId { get; set; }
        public string Nome { get; set; }
        public decimal Preco { get; set; }
        public int Quantidade { get; set; }
        public string ImagemUrl { get; set; }
        public decimal Subtotal => Preco * Quantidade;
    }
}