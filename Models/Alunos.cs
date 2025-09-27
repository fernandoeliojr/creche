using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Creche.Models
{
    public class Alunos
    {
        [Key]
        [Display(Name = "ID do Aluno")]
        public int Id { get; set; }

        [Required(ErrorMessage = "O nome do aluno é obrigatório.")]
        [MinLength(3, ErrorMessage = "O nome do aluno deve ter no mínimo 3 caracteres.")]
        [MaxLength(100, ErrorMessage = "O nome do aluno não pode exceder 100 caracteres.")]
        [Display(Name = "Nome do Aluno")]
        public string Nome { get; set; } = string.Empty;

        [Required(ErrorMessage = "A data de nascimento do aluno é obrigatória.")]
        [Display(Name = "Data de Nascimento")]
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:dd/MM/yyyy}", ApplyFormatInEditMode = true)]
        public DateTime DataNascimento { get; set; } = DateTime.MinValue;

        [Required(ErrorMessage = "O nome do responsável é obrigatório.")]
        [MinLength(3, ErrorMessage = "O nome do responsável deve ter no mínimo 3 caracteres.")]
        [MaxLength(100, ErrorMessage = "O nome do responsável não pode exceder 100 caracteres.")]
        [Display(Name = "Nome do Responsável")]
        public string Responsavel { get; set; } = string.Empty;

        [Required(ErrorMessage = "O telefone do responsável é obrigatório.")]
        [RegularExpression(@"^\d{10,11}$", ErrorMessage = "O telefone do responsável deve conter 10 ou 11 dígitos.")]
        [Display(Name = "Telefone do Responsável")]
        public string TelefoneResponsavel { get; set; } = string.Empty;

        [Required(ErrorMessage = "O endereço do aluno é obrigatório.")]
        [MinLength(5, ErrorMessage = "O endereço deve ter no mínimo 5 caracteres.")]
        [MaxLength(200, ErrorMessage = "O endereço não pode exceder 200 caracteres.")]
        [Display(Name = "Endereço do Aluno")]
        public string Endereco { get; set; } = string.Empty;

        [DisplayName("Aluno ativo")]
        [Required(ErrorMessage = "O status do aluno é obrigatório.")]
        [Range(typeof(bool), "true", "true", ErrorMessage = "O aluno deve ser marcado como ativo ou não.")]
        public bool Ativo { get; set; } = true;
    }
}
