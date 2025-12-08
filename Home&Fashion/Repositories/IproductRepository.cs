using Home_Fashion.Dto;
using Home_Fashion.Models;

namespace Home_Fashion.Repositories
{
    public interface IproductRepository
    {
        void addSomeProduct(List<productModel> products);
        void addSomeProductDto(List<productDto> products);
        bool deleteProduct(int id);
        List<productModel> GetProduct();
        List<productModel> GetProductById(int id);
        List<productDto> GetProductDto();
        List<productModel> GetProductsOrder();
        List<productDto> GetProductsOrderDto();
        dynamic GetProductWithCategory();
    }
}