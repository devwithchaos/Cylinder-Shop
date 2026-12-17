using System.ComponentModel.DataAnnotations;

namespace CylinderShop.Models
{
    public class Part
    {
        public int ID { get; set; }
        [Range(0, int.MaxValue)]
        public required int Supplier_ID {  get; set; }
        public required string Number { get; set; }
        public required string Description { get; set; }
        [Range (0, double.MaxValue)]
        public required double Cost { get; set; }


    }
}
