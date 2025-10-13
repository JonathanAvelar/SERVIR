using System.Collections.Generic;

namespace Servir.Models
{
    public class CatalogoViewModel
    {
        public List<Produto> Produtos { get; set; }
        public List<string> Categorias { get; set; }
        public string CategoriaAtual { get; set; }
    }
}
