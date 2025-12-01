using Home_Fashion.Models;
using System.ComponentModel.DataAnnotations.Schema;

namespace Home_Fashion.Dto
{
    public class productDto
    {
        public string nameProduct { get; set; }

        public int costProduct { get; set; }
        public string descreption { get; set; } = string.Empty;
        public int categoryId { get; set; }

    }
}
