using Home_Fashion.Dto;
using Home_Fashion.Models;
using Home_Fashion.Repositories;

namespace Home_Fashion.Services
{
    public class categoryService
    {
        private readonly categoryRepository _repository = new();

        public List<CategoryModel> GetCategory()
        {
            return _repository.GetCategory();
        }
        public List<categoryDto> GetCategoryDto()
        {

            return _repository.GetCategoryDto();
         
        }

        public void addCategory(CategoryModel category)
        {
            _repository.addCategory(category);
           
        }

        public void addCategoryDto(categoryDto category)
        {
            _repository.addCategoryDto(category);
        }
    }
}
