using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Creche.Models
{
    public class Profissionais
    {
        [Key]
        [DisplayName("ID do Profissional")]
        public int Id { get; set; }

        [Required(ErrorMessage = "O nome é obrigatório.")]
        [MinLength(3, ErrorMessage = "O nome deve ter no mínimo 3 caracteres.")]
        public string Nome { get; set; } = string.Empty;

        [DisplayName("Cargo do profissional")]
        [Required(ErrorMessage = "O cargo é obrigatório.")]
        [MinLength(3, ErrorMessage = "O cargo deve ter no mínimo 3 caracteres.")]
        public string Cargo { get; set; } = string.Empty;

        [DisplayName("E-mail do profissional")]
        [Required(ErrorMessage = "O e-mail é obrigatório.")]
        public string Email { get; set; } = string.Empty;
        
        [DisplayName("Telefone do profissional")]
        [RegularExpression(@"^\d{10,11}$", ErrorMessage = "O telefone deve conter 10 ou 11 dígitos.")]
        public string Telefone { get; set; } = string.Empty;

    }
}
