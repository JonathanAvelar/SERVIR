using Microsoft.AspNetCore.Mvc.ViewFeatures;
using System.ComponentModel.DataAnnotations;
using System.Collections.Generic; 

namespace Servir.Models 
{
    public class Produto
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "O Nome é Obrigatorio")]
        [StringLength(100, ErrorMessage = "O Nome deve ter no máximo 100 caracteres")]
        public string Nome { get; set; }

        [StringLength(500, ErrorMessage = "A Descrição deve ter no máximo 500 caracteres")]
        public string Descricao { get; set; }

        [Required(ErrorMessage = "O Preço é Obrigatorio")]
        [Range(0.01, double.MaxValue, ErrorMessage = "O Preço deve ser maior que zero")]
        public decimal Preco { get; set; }

        
        [Required(ErrorMessage = "A Categoria é Obrigatoria")]
        public string Categoria { get; set; }

        
        public string ImagemUrl { get; set; } 

        public bool Disponivel { get; set; } = true;

        
        [Range(0, int.MaxValue, ErrorMessage = "A Quantidade em estoque não pode ser negativa")]
        public int EstoqueQuantidade { get; set; } = 0; 

        
        public virtual ICollection<ItemPedido> ItensPedido { get; set; }
        public virtual ICollection<Favorito> Favoritos { get; set; }
    }
}
