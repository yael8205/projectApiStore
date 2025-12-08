using Home_Fashion.Dto;
using Home_Fashion.Models;
using Home_Fashion.Repositories;

namespace Home_Fashion.Services
{
    public class orderService : IorderService
    {
        private readonly IorderRepository _repository;
        public orderService(IorderRepository iorderRepository)
        {
            _repository = iorderRepository;
        }
        public dynamic GetOrders()
        {

            return _repository.GetOrders();
        }
        public void addOrderDto(orderDto orderDto)
        {

            _repository.addOrderDto(orderDto);
        }

        public List<orderDto> GetOrdersDto()
        {
            return _repository.GetOrdersDto();
        }
    }
}
