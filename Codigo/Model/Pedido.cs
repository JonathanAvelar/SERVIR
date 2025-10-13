using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Servir.Models
{
    public class Pedido
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int UsuarioId { get; set; }
        [ForeignKey("UsuarioId")]
        public virtual Usuario Usuario { get; set; }

        public DateTime DataPedido { get; set; } = DateTime.Now;

        [Required]
        public string StatusPedido { get; set; } = "Recebido";

        [Required]
        public decimal ValorTotal { get; set; }

        [Required]
        public string EnderecoEntrega { get; set; }

        [Required]
        public string FormaPagamento { get; set; }

        // ▼▼▼ ADICIONE ESTA LINHA ▼▼▼
        public virtual ICollection<ItemPedido> Itens { get; set; }
    }
}