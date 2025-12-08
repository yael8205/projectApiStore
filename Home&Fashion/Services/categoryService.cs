using Home_Fashion.Dto;
using Home_Fashion.Models;
using Home_Fashion.Repositories;

namespace Home_Fashion.Services
{
    public class categoryService : IcategoryService
    {
        private readonly IcategoryRepository _repository;

        public categoryService(IcategoryRepository icategoryRepository)
        {
            _repository = icategoryRepository;
        }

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
