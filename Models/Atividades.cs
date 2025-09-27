using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Creche.Models
{
    public class Atividades
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "A descrição da atividade é obrigatória.")]
        [MinLength(5, ErrorMessage = "A descrição deve ter no mínimo 5 caracteres.")]
        [MaxLength(255, ErrorMessage = "A descrição não pode exceder 255 caracteres.")]
        //[Display(Name = "Descrição da Atividade")]
        [DisplayName("Descrição da Atividade")]
        public string Descricao { get; set; } = string.Empty;

        [Required(ErrorMessage = "O responsável pela atividade é obrigatório.")]
        //        [DisplayName("Responsável pela Atividade")]
        [DisplayName("Responsável pela Atividade")]
        public int ProfissionalId { get; set; }
        public Profissionais Profissional { get; set; }

        [Display(Name = "Data da Atividade")]
        [DataType(DataType.Date)]
        public DateTime Data { get; set; } = DateTime.MinValue;
    }
}
