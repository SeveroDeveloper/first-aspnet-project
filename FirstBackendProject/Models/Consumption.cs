using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FirstBackendProject.Models
{
    [Table("Consumptions")]
    public class Consumption
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Description is mandatory")]
        public string Description { get; set; }

        [Required(ErrorMessage = "Date is mandatory")]
        public DateTime Date { get; set; }

        [Required(ErrorMessage = "Price is mandatory")]
        public decimal Price { get; set; }

        [Required(ErrorMessage = "Km is mandatory")]
        public decimal Km { get; set; }

        [Required(ErrorMessage = "Fuel type is mandatory")]
        [Display(Name = "Fuel type")]
        public FuelType FuelType { get; set; }

        [Required(ErrorMessage = "Vehicle is mandatory")]
        [Display(Name = "Vehicle")]
        public int VehicleId { get; set; }

        [ForeignKey("VehicleId")]
        public Vehicle Vehicle { get; set; }

    }

    public enum FuelType {
        Gasoline,
        Ethanol,
        Diesel,
        Electric,
        Hybrid
    }
}
