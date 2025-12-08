using Home_Fashion.Dto;
using Home_Fashion.Models;
using Home_Fashion.Repositories;
using Home_Fashion.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Home_Fashion.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class userController : ControllerBase
    {
        private readonly IuserService _userService ;
        public userController(IuserService iuserService)
        {
            _userService = iuserService;
        }

        [HttpPost]
        public IActionResult createUserByProc([FromBody] userDto user)
        {
            try
            {
                int res = _userService.createUserByProc(user);
                return Ok(res);
            }
            catch (Exception ex)
            {
                Console.WriteLine("failed create user", ex);
                return BadRequest("user not create");
            }

        }
        [HttpPost]
        [Route("tranAddUsers")]
        public IActionResult tranCreate2Users([FromBody] List<userDto> users)
        {
            try
            {
                bool res = _userService.tranCreate2Users(users);
                return Ok(res);
            }
            catch (Exception ex)
            {
                Console.WriteLine("failed create user", ex);
                return BadRequest("user not create");
            }

        }

        [HttpGet]
        public IActionResult GetProduct()
        {
            return Ok(_userService.GetUser());
        }
        [HttpGet]
        [Route("getUserDto")]
        public IActionResult GetProductDto()
        {
            return Ok(_userService.GetUserDto());
        }
        [HttpPost]
        [Route("addUser")]
        public void addUser([FromBody] userModel user)
        {
            _userService.addUser(user);
        }
        [HttpPost]
        [Route("addUserDto")]
        public IActionResult addUserDto([FromBody] userDto user)
        {
            _userService.addUserDto(user);
            return Ok("success new user added");
        }
    }
}
