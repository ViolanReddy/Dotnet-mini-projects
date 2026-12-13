using System.ComponentModel.DataAnnotations;

namespace TVDeliverySystem.Models
{
    public class TVDelivery
    {   
        [Required(ErrorMessage = "Please select a TV Type.")]
        public string TVType { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please enter the TV Price.")]
        [Range(typeof(decimal), "0.01", "1000000", 
            ErrorMessage = "TV Price must be greater than zero.")]
        public decimal TVPrice { get; set; }

        [Range(1, 1, ErrorMessage = "Only one TV is allowed per delivery.")]
        public int Quantity { get; set; }

        [Required(ErrorMessage = "Please enter the delivery address.")]
        public string DeliveryAddress { get; set; } = string.Empty;

        [Range(typeof(decimal), "0.01", "100000",
            ErrorMessage = "Kilometres must be greater than zero.")]
        public decimal Kilometers { get; set; }
        public decimal DeliveryFee { get; set; }
        public decimal TotalAmount { get; set; }

    }
}