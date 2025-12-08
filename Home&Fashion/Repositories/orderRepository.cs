using Home_Fashion.Data;
using Home_Fashion.Dto;
using Home_Fashion.Models;
using Microsoft.EntityFrameworkCore;

namespace Home_Fashion.Repositories
{
    public class orderRepository : IorderRepository
    {
        StoreContext context;
        //= StoreContextFactory.CreateContext();
        public orderRepository(StoreContext storeContext)
        {
            context = storeContext;
        }
        public dynamic GetOrders()
        {
            var a = context.users.Include(x => x.orders)
                               .Select(x => new
                               {
                                   x.name,
                                   order = x.orders.Select(y => y.product)

                               })
                               .ToList();
            return a;
        }
        public List<orderDto> GetOrdersDto()
        {
            return context.orders.Select(c => new orderDto { userId = c.userId, productId = c.productId, qty = c.qty }).ToList();
        }
        //public List<OrderModel> GetCategory()
        //{
        //    return context.categories.ToList();
        //}
        //public List<orderDto> GetOrderDto()
        //{

        //    var a = context.users.Include(x => x.orders)
        //                       .Select(x => new orderDto 
        //                       {
        //                           x.name,
        //                           order = x.orders.Select(y => y.product)

        //                        })
        //                       .ToList();
        //    return a;
        //}
        //}

        public void addOrderDto(orderDto orderDto)
        {
            var a = new OrderModel { userId = orderDto.userId, productId = orderDto.productId, qty = orderDto.qty };
            context.orders.Add(a);
            context.SaveChanges();
        }

    }
}
