using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Servir.Models
{
    public class ItemPedido
    {
        [Key]
        public int Id { get; set; }

        // Relacionamento com Pedido
        [Required]
        public int PedidoId { get; set; }
        [ForeignKey("PedidoId")]
        public virtual Pedido Pedido { get; set; }

        // Relacionamento com Produto
        [Required]
        public int ProdutoId { get; set; } // Propriedade que estava faltando
        [ForeignKey("ProdutoId")]
        public virtual Produto Produto { get; set; }

        // Detalhes do item no momento da compra
        [Required]
        public string NomeProduto { get; set; } // Propriedade que estava faltando

        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "A quantidade deve ser de pelo menos 1")]
        public int Quantidade { get; set; } // Propriedade que estava faltando

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal PrecoUnitario { get; set; }
    }
}