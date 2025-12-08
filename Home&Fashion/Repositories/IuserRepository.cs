using Home_Fashion.Dto;
using Home_Fashion.Models;

namespace Home_Fashion.Repositories
{
    public interface IuserRepository
    {
        void addUser(userModel user);
        void addUserDto(userDto user);
        int createUserByProc(userDto user);
        List<userModel> GetUser();
        List<userDto> GetUserDto();
        bool tranCreate2Users(List<userDto> users);
    }
}