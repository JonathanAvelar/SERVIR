using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace Servir.Models
{
    public class Complemento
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

        public bool Disponivel { get; set; } = true;

    }
}
