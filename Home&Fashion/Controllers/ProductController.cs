using Home_Fashion.Dto;
using Home_Fashion.Models;
using Home_Fashion.Repositories;
using Home_Fashion.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;


namespace Home_Fashion.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private readonly IproductService _productService ;
        public ProductController(IproductService iproductService)
        {
            _productService = iproductService;
        }

        [HttpGet]
        public IActionResult GetProduct()
        {
            return Ok(_productService.GetProduct());
        }
        [HttpGet]
        [Route("getProductDto")]
        public IActionResult GetProductDto()
        {
            return Ok(_productService.GetProductDto());
        }
        [HttpGet("{id}")]
        public IActionResult GetProductById(int id)
        {
            return Ok(_productService.GetProductById(id));
        }

        //[HttpGet]
        //[Route("GetProductByIdDto{id}")]
        //public IActionResult GetProductByIdDto(int id)
        //{
        //    return Ok(_productService.GetProductByIdDto(id));
        //}
        [HttpGet]
        [Route("orderBy")]
        public IActionResult GetProductsOrder()
        {
            return Ok(_productService.GetProductsOrder());
        }
        [HttpGet]
        [Route("orderByDto")]
        public IActionResult GetProductsOrderDto()
        {
            return Ok(_productService.GetProductsOrder());
        }
        [HttpGet]
        [Route("productCategory")]

        public IActionResult GetProductWithCategory()
        {
            return Ok(_productService.GetProductWithCategory());

        }

        [HttpPut]
        public IActionResult deleteProduct(int id)
        {
            return Ok(_productService.deleteProduct(id));

        }
        [HttpPost]
        public IActionResult addSomeProduct([FromBody] List<productModel> products)
        {
            _productService.addSomeProduct(products);
            return Ok("succes");
        }
        [HttpPost]
        [Route("addProductDto")]

        public IActionResult addSomeProductDto([FromBody] List<productDto> products)
        {
            _productService.addSomeProductDto(products);
            return Ok("succes");
        }

        //[HttpGet("{id}")]
        //public IActionResult GetProductById(int id)
        //{

        //    productModel? pm=productsList.Find(x => x.productId == id);
        //    if(pm == null)
        //    {
        //        return BadRequest("not found product");
        //    }
        //    else
        //    {
        //        return Ok(pm);
        //    }

        //}
        //[HttpPost]
        //public IActionResult AddProduct([FromBody] productModel newProduct)
        //{
        //    try
        //    {
        //        productModel? pm = productsList.Find(x => x.productId == newProduct.productId);

        //        if(pm!=null)
        //        {
        //            return BadRequest("Exists a product with this id");
        //        }
        //        else
        //        {
        //           productsList.Add(newProduct);
        //            return Ok(productsList);
        //        }

        //    }
        //    catch(Exception ex)
        //    {
        //        return BadRequest(ex.Message);

        //    }

        //}
        //[HttpPut("{id}")]
        //    public IActionResult UpdateProduct(int id ,[FromBody] productModel updateProduct)
        //    {
        //        try
        //        {
        //            productModel? pm = productsList.Find(x => x.productId == id);
        //            if(pm!=null)
        //            {

        //                pm.nameProduct = updateProduct.nameProduct;
        //                pm.costProduct = updateProduct.costProduct;
        //                pm.imageProduct = updateProduct.imageProduct;
        //                pm.categoryProduct = updateProduct.categoryProduct;
        //                pm.existProduct = updateProduct.existProduct;
        //                pm.descreption = updateProduct.descreption;
        //                return Ok(productsList);
        //}
        //            else
        //            {
        //                return BadRequest("not exists product");

        //            }

        //        }
        //    catch (Exception ex)
        //    {
        //        return BadRequest(ex.Message);

        //    }
        //}

        //[HttpGet]
        //[Route("GetPermitRequests")]
        //public IActionResult GetPermitRequests([FromQuery] int page = 1, [FromQuery] int size=3)
        //{
        //    var pageDataProduct=productsList.Skip((page-1)*size).Take(size).ToList();
        //    var resulePage = new
        //    {
        //        data = pageDataProduct,
        //    currentPage=page,
        //    pageSize = size,
        //    totalItem=productsList.Count
        //    };

        //    return Ok(resulePage);
        //}




    }
}
