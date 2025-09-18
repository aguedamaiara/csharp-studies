using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace CatalogoApi.Models
{
    public class TravelPackage
    {
            [Key]
            [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
            public int Id { get; set; }

            [Required]
            [MaxLength(200)]
            public string Title { get; set; }

            public string Description { get; set; }

            [Column(TypeName = "decimal(10,2)")]
            public decimal Price { get; set; }

            public int Duration { get; set; }

            // Destination pode ser nulo
            public int? DestinationId { get; set; }

            [ForeignKey("DestinationId")]
            public Destination? Destination { get; set; }

            [Required]
            public int CompanyId { get; set; }

            [ForeignKey("CompanyId")]
            public Company? Company { get; set; }

            [Required]
            public bool IsDeleted { get; set; } = false;
        }
    }

