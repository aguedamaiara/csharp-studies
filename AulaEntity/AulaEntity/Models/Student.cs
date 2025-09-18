using AulaEntity.Models;
using System.ComponentModel.DataAnnotations;


public class Student
{
    [Key]
    public int Id { get; set; }

    public string Name { get; set; }

    public int GradeId { get; set; }

    public Grade? Grade { get; set; }
}
