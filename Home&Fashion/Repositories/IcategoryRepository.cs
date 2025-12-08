using Home_Fashion.Dto;
using Home_Fashion.Models;

namespace Home_Fashion.Repositories
{
    public interface IcategoryRepository
    {
        void addCategory(CategoryModel category);
        void addCategoryDto(categoryDto category);
        List<CategoryModel> GetCategory();
        List<categoryDto> GetCategoryDto();
    }
}