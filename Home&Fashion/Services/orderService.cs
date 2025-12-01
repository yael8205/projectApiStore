using Home_Fashion.Models;
using Home_Fashion.Repositories;

namespace Home_Fashion.Services
{
    public class orderService
    {
        private readonly orderRepository _repository = new();
        public dynamic GetOrders()
        {

            return _repository.GetOrders();
        }
        public void addOrderDto(int userId, int productId, int qty)
        {

            _repository.addOrderDto(userId, productId, qty);
        }
    }
}
