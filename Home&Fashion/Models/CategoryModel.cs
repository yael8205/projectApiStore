using System.ComponentModel.DataAnnotations;

namespace Home_Fashion.Models
{
    public class CategoryModel
    {
        public int id { get; set; }

        //[Required]
        //public int categoryId { get; set; }
        [MinLength(3)]
        public string categoryName { get; set; }
        public ICollection<productModel> products { get; set; } = new List<productModel>();


    }
}
