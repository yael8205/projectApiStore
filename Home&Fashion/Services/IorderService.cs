using Home_Fashion.Dto;

namespace Home_Fashion.Services
{
    public interface IorderService
    {
        void addOrderDto(orderDto orderDto);
        dynamic GetOrders();
        List<orderDto> GetOrdersDto();
    }
}