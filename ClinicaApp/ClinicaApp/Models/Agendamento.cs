using System;
using System.ComponentModel.DataAnnotations;

namespace ClinicaApp.Models
{
    public class Agendamento
    {
        [Key]
        public int AgendamentoId { get; set; }

        [Required]
        public string Cliente { get; set; }

        [Required]
        public string Especialidade { get; set; }

        [Required]
        public string Medico { get; set; }

        [Required]
        public DateTime DataConsulta { get; set; }

        [Required]
        public string TipoAtendimento { get; set; }
    }
}
