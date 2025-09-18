using System.Collections.Generic;

namespace AulaEntity.Models
{
    public class Grade
    {
        public int GradeId { get; set; }
        public string GradeName { get; set; }
        public List<Student> Students { get; set; } // Adicione esta propriedade
    }

}
