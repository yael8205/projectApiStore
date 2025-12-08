using Home_Fashion.Dto;
using Home_Fashion.Models;
using Home_Fashion.Repositories;
using Home_Fashion.Services;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace Home_Fashion.Controllers
{  [Route("api/[controller]")]
        [ApiController]
    public class categoryController:ControllerBase
    {
      
        private readonly IcategoryService _categoryService ;
        public categoryController(IcategoryService icategoryService )
        {
            _categoryService = icategoryService;
        }

        [HttpGet]
        public IActionResult GetCategory()
        {
            return Ok(_categoryService.GetCategory());
        }
        [HttpGet]
        [Route("getCategoryDto")]
        public IActionResult GetCategoryDto()
        {
            return Ok(_categoryService.GetCategoryDto());
        }
        [HttpPost]
        [Route("addCategory")]
        public void addCategory([FromBody] CategoryModel category)
        {
            _categoryService.addCategory(category);
        }
        [HttpPost]
        [Route("addCategoryDto")]
        public IActionResult addCategoryDto([FromBody] categoryDto category)
        {
            _categoryService.addCategoryDto(category);
            return Ok("success new user added");
        }
    }
}
