using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Creche.Models
{
    public class Materiais
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "A descrição do material é obrigatória.")]
        [DisplayName("Descrição")]
        public string Descricao { get; set; } = string.Empty;

        [DisplayName("Aluno responsável pelo Material")]
        public int AlunoId { get; set; }
        public Alunos Aluno { get; set; }


        [DisplayName("Data da Entrega")]
        [DataType(DataType.Date)]
        public DateTime DataEntrega { get; set; } = DateTime.MinValue;

        [DisplayName("Data da Devolução")]
        [Required(ErrorMessage = "A data de devolução é obrigatória.")]
        [DataType(DataType.Date)]
        public DateTime DataDevolucao { get; set; } = DateTime.MinValue;

        [DisplayName("Entregue?")]
        public bool Entregue { get; set; } = false;
    }
}
