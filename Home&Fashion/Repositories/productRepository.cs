using Home_Fashion.Data;
using Home_Fashion.Dto;
using Home_Fashion.Models;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace Home_Fashion.Repositories
{
    public class productRepository : IproductRepository
    {
        StoreContext context;
            // = StoreContextFactory.CreateContext();

        public productRepository(StoreContext storeContext)
        {
            context = storeContext;
        }

        public List<productModel> GetProduct()
        {
            return context.products.Where(x => x.isDeleted == false).ToList();
        }
        public List<productDto> GetProductDto()
        {

            return context.products.Select(c => new productDto
            {
                nameProduct = c.nameProduct,
                costProduct = c.costProduct,
                descreption = c.descreption,
                categoryId = c.categoryId
            }).ToList();
        }
        public List<productModel> GetProductById(int id)
        {
            return context.products.Where(x => x.categoryId == id && x.isDeleted == false).ToList();
        }
        //????????
        //public List<productDto> GetProductByIdDto(int id)
        //{
        //    return context.products.Select(x => new productDto
        //    {
        //        nameProduct = x.nameProduct,
        //        costProduct = x.costProduct,
        //        descreption = x.descreption,

        //    }).Where(x => x.categoryId == id).ToList();
        //}
        public List<productModel> GetProductsOrder()
        {
            return context.products.Where(x => x.isDeleted == false).OrderBy(x => x.nameProduct).ToList();
        }
        public List<productDto> GetProductsOrderDto()
        {
            return context.products.Select(c => new productDto
            {
                nameProduct = c.nameProduct,
                costProduct = c.costProduct,
                descreption = c.descreption,
            }).OrderBy(c => c.nameProduct).ToList();

        }
        public dynamic GetProductWithCategory()
        {
            var productCategory = context.categories
                .Include(x => x.products)
                //.Where(x=>x.Select(x.products.Select(z=> z.isDeleted==false))

                .Select(a => new
                {
                    a.categoryName,
                    Product = a.products.Select(x => x.nameProduct)
                }).ToList();
            return productCategory;
        }
        public bool deleteProduct(int id)
        {
            var product = context.products.FirstOrDefault(p => p.id == id);
            if (product != null)
            {
                product.isDeleted = true;
                context.SaveChanges();
                return true;
            }
            return false;
        }

        public void addSomeProduct(List<productModel> products)
        {
            context.products.AddRange(products);
            context.SaveChanges();
        }
        public void addSomeProductDto(List<productDto> products)
        {
            for (int i = 0; i < products.Count; i++)
            {
                var a = new productModel
                {
                    nameProduct = products[i].nameProduct,
                    costProduct = products[i].costProduct,
                    descreption = products[i].descreption,
                    categoryId = products[i].categoryId,
                    imageProduct = "",
                    existProduct = "true",
                    isDeleted = false

                };

                context.products.Add(a);
                context.SaveChanges();

            }

        }





    }
}
