using System.Text.Json.Serialization;

namespace Home_Fashion.Models
{
    public class userModel
    {
        public int id { get; set; }
        public string name { get; set; } = string.Empty;
        public string userName { get; set; } = string.Empty;

        public string email { get; set; } = string.Empty;
        public string phone { get; set; } = string.Empty;
       public ICollection<OrderModel> orders { get; set; } = new List<OrderModel>();


        //public userModel(string uderId,string firstName, string lastName)
        //{
        //    this.uderId = uderId;   
        //    this.firstName = firstName;
        //    this.lastName = lastName;
        //}
    }
}
