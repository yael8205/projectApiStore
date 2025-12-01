using System.ComponentModel.DataAnnotations;

namespace Home_Fashion.Models
{
    public class ShoppingCartModel
    {
        public int id { get; set; }
        [Required]
        public string userId { get; set; }
        public string productId { get; set; }

        public userModel user { get; set; }

    }

}
