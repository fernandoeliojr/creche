using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Creche.Models
{
    public class Turmas
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "O nome da turma é obrigatório.")]
        [MinLength(3, ErrorMessage = "O nome da turma deve ter no mínimo 3 caracteres.")]
        public string Descricao { get; set; } = string.Empty;

        [Required(ErrorMessage = "O responsável pela turma é obrigatório.")]
        [DisplayName("Responsável pela Turma")]
        public int ProfissinalId { get; set; }

        public Profissionais Profissional { get; set; }

    }
}
