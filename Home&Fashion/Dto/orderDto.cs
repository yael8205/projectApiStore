using Home_Fashion.Models;
using System.ComponentModel.DataAnnotations.Schema;

namespace Home_Fashion.Dto
{
    public class orderDto
    {
        public int userId { get; set; }
        public int productId { get; set; }
        public int qty { get; set; }
    }
}
