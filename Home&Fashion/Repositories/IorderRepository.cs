using Home_Fashion.Dto;

namespace Home_Fashion.Repositories
{
    public interface IorderRepository
    {
        void addOrderDto(orderDto orderDto);
        dynamic GetOrders();
        List<orderDto> GetOrdersDto();
    }
}