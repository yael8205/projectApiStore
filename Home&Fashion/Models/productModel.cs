using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace Home_Fashion.Models
{
    public class productModel
    {
        public int id { get; set; }

        //public int productId { get; set; }

        //[Required]
        public string nameProduct { get; set; }

        public int costProduct { get; set; }

        public string imageProduct { get; set; }= string.Empty;
        


        public int categoryId   { get; set; }

        [ForeignKey("categoryId")]
        public CategoryModel categoryOfProduct { get; set; }

        //[JsonIgnore]
        //public List<userModel> users { get; set; }


        public string existProduct { get; set; } =  string.Empty;
        public string descreption { get; set; } = string.Empty;

        public ICollection<OrderModel> orders { get; set; } = new List<OrderModel>();
        public bool isDeleted { get; set; } = false;

    }
}
