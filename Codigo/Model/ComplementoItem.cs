
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Servir.Models
{
    public class ComplementoItem
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public int ItemPedidoId { get; set; }

        [ForeignKey("ItemPedidoId")]
        public virtual ItemPedido ItemPedido { get; set; }


        [Required]
        public int ComplementoId { get; set; }

        [ForeignKey("ComplementoId")]
        public virtual Complemento Complemento { get; set; }

        [Required]
        public decimal PrecoUnitario { get; set; }

    }
}
