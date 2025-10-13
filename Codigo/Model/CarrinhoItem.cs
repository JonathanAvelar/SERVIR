using System.Text.Json.Serialization;

namespace Servir.Models
{
    public class CarrinhoItem
    {
        public int ProdutoId { get; set; }

        [JsonIgnore] // Ignora esta propriedade durante a serialização para a sessão
        public Produto Produto { get; set; }

        public int Quantidade { get; set; }
        public decimal PrecoUnitario { get; set; }

        public decimal SubTotal => Quantidade * PrecoUnitario;
    }
}
