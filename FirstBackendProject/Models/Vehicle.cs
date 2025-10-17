using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FirstBackendProject.Models
{
    [Table("Vehicles")]
    public class Vehicle
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Name is mandatory!")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Plate is mandatory!")]
        public string Plate { get; set; }

        [Required(ErrorMessage = "Manufacturing year is mandatory!")]
        [Display(Name = "Manufacturing Year")]
        public int ManufacturingYear { get; set; }

        [Required(ErrorMessage = "Model year is mandatory!")]
        [Display(Name = "Model Year")]
        public int ModelYear { get; set; }

        public ICollection<Consumption> Consumptions { get; set; }
    }
}
