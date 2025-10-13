using System.ComponentModel.DataAnnotations;
using System.Diagnostics.Contracts;

namespace Servir.Models
{
    public class Usuario
    {
        [Key]
        public int Id { get; set; }
        [Required(ErrorMessage = "O Nome é Obligatorio")]
        [StringLength(100, ErrorMessage = "O Nome deve ter no máximo 50 caracteres")]
        public string Nome { get; set; }
        [Required(ErrorMessage = "O Email é Obligatorio")]
        [EmailAddress(ErrorMessage = "O Email é inválido")]
        [StringLength(100, ErrorMessage = "O Email deve ter no máximo 100 caracteres")]
        public string Email { get; set; }
        [Required(ErrorMessage = "A Senha é Obligatoria")]
        [StringLength(6, ErrorMessage = "A Senha deve ter entre 6 e 100 caracteres")]

        [Phone(ErrorMessage = "O Telefone é inválido")]
        public string Telefone { get; set; }
        public string Endereço { get; set; }

        [Required(ErrorMessage = "O tipo de usuário é obrigatorio")]
        public string TipoUsuario { get; set; }

        public DateTime DataCadastro { get; set; } = DateTime.Now;
        public virtual ICollection<Pedido> Pedidos { get; set; } 
        public virtual ICollection<Avaliacao> Avaliaçoes { get; set; }




    }
}
