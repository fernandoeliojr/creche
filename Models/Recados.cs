using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Creche.Models
{
    public class Recados
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Informe a data do Recado")]
        [DisplayName("Data do Recado")]
        [DataType(DataType.Date)]
        public DateTime DataRecado { get; set; } = DateTime.MinValue;

        [DisplayName("Descrição do Recado")]
        [StringLength(255, ErrorMessage = "Tamanho máximo atingido!")]
        [MinLength(5, ErrorMessage = "O recado deve conter no minímo 5 caracteres")]
        public string DescricaoRecado { get; set; } = string.Empty;

        [DisplayName("Profissional responsável pelo Recado")]
        [Required(ErrorMessage = "Informe o responsável pelo recado")]
        public int ProfissionalId { get; set; }

        public Profissionais Profissional { get; set; }


    }
}
