using Home_Fashion.Data;
using Home_Fashion.Dto;
using Home_Fashion.Models;
using Microsoft.AspNetCore.DataProtection.KeyManagement.Internal;

namespace Home_Fashion.Repositories
{
    public class categoryRepository : IcategoryRepository
    {
        StoreContext context;
        //= StoreContextFactory.CreateContext();
        public categoryRepository(StoreContext storeContext)
        {
            context = storeContext; 
        }

        public List<CategoryModel> GetCategory()
        {
            return context.categories.ToList();
        }
        public List<categoryDto> GetCategoryDto()
        {

            return context.categories.Select(k => new categoryDto
            {
                categoryName = k.categoryName,
            }).ToList();
        }

        public void addCategory(CategoryModel category)
        {
            context.categories.Add(category);
            context.SaveChanges();
        }

        public void addCategoryDto(categoryDto category)
        {

            var a = new CategoryModel
            {
                categoryName = category.categoryName
            };

            context.categories.Add(a);
            context.SaveChanges();



        }

    }


}
