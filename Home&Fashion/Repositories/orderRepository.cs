using Home_Fashion.Data;
using Home_Fashion.Dto;
using Home_Fashion.Models;
using Microsoft.EntityFrameworkCore;

namespace Home_Fashion.Repositories
{
    public class orderRepository
    {
        StoreContext context = StoreContextFactory.CreateContext();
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

        public void addOrderDto(int userId,int productId,int qty)
        {
          var  newOrder = new OrderModel {userId=userId,productId=productId,qty=qty };
            context.orders.Add(newOrder);
            context.SaveChanges();
        }

    }
}
