using System.ComponentModel.DataAnnotations;

namespace ClinicaApp.Models
{
    public class Cliente
    {
        [Key]
        public int ClienteId { get; set; }

        [Required]
        [Display(Name = "Nome do cliente")]
        public string? Nome { get; set; }

        [Display(Name = "Data de Nascimento")]
        [DataType(DataType.Date)]
        public DateTime DtNasc { get; set; }

        [Display(Name = "Salario")]
        public decimal Salario { get; set; }

    }
}
