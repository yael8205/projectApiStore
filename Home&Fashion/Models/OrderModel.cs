using System.ComponentModel.DataAnnotations.Schema;

namespace Home_Fashion.Models
{
    public class OrderModel
    {
        public int id { get; set; }
        public int userId { get; set; }

        [ForeignKey("userId")]
        public userModel user { get; set; }
        public int productId { get; set; }

        [ForeignKey("productId")]
        public productModel product { get; set; }

        public int qty { get; set; }

    }
}
