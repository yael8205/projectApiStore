using System.Collections.Concurrent;
using System.ComponentModel.DataAnnotations.Schema;
using Home_Fashion.Models;

namespace Home__Fashion.Models
{
    public class OrderItem
    {
        public int id { get; set; }
        public OrderModel order { get; set; }
        public int productId { get; set; }
        [ForeignKey("productId")]
        public productModel product { get; set; }
        public int qty { get; set; }


    }
}