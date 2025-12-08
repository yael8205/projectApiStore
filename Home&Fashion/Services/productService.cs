using Home_Fashion.Dto;
using Home_Fashion.Models;
using Home_Fashion.Repositories;
namespace Home_Fashion.Services
{
    public class productService : IproductService
    {
        private readonly IproductRepository _repository;// = new();

        public productService(IproductRepository iproductRepository)
        {
            _repository = iproductRepository;
        }
        public List<productModel> GetProduct()
        {
            return _repository.GetProduct();
        }
        public List<productDto> GetProductDto()
        {
            return _repository.GetProductDto();
        }
        public List<productModel> GetProductById(int id)
        {
            return _repository.GetProductById(id);
        }
        //public List<productDto> GetProductByIdDto(int id)
        //{
        //    return _repository.GetProductByIdDto(id);
        //}
        public List<productModel> GetProductsOrder()
        {
            return _repository.GetProductsOrder();
        }
        public List<productDto> GetProductsOrderDto()
        {
            return _repository.GetProductsOrderDto();
        }
        public dynamic GetProductWithCategory()
        {
            return _repository.GetProductWithCategory();
        }
        public bool deleteProduct(int id)
        {
            return _repository.deleteProduct(id);

        }
        public void addSomeProduct(List<productModel> products)
        {
            _repository.addSomeProduct(products);
        }
        public void addSomeProductDto(List<productDto> products)
        {
            _repository.addSomeProductDto(products);
        }
    }
}
