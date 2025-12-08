using Home_Fashion.Dto;
using Home_Fashion.Models;
using Home_Fashion.Repositories;

namespace Home_Fashion.Services
{
    public class userService : IuserService
    {
        private readonly IuserRepository _repository;

        public userService(IuserRepository iuserRepository)
        {
            _repository = iuserRepository;
        }
        public int createUserByProc(userDto user)
        {
            return _repository.createUserByProc(user);
        }
        public bool tranCreate2Users(List<userDto> users)
        {
            return _repository.tranCreate2Users(users);
        }
        public List<userModel> GetUser()
        {
            return _repository.GetUser();
        }
        public List<userDto> GetUserDto()
        {
            return _repository.GetUserDto();
        }
        public void addUser(userModel user)
        {
            _repository.addUser(user);
        }
        public void addUserDto(userDto user)
        {
            _repository.addUserDto(user);
        }
    }
}
