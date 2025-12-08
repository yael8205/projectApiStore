using Home_Fashion.Data;
using Home_Fashion.Dto;
using Home_Fashion.Models;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace Home_Fashion.Repositories
{
    public class userRepository : IuserRepository
    {
        StoreContext context;//= StoreContextFactory.CreateContext();
        public userRepository(StoreContext storeContext)
        {
            context = storeContext;
        }
        public int createUserByProc(userDto user)
        {
            var outputParam = new SqlParameter()
            {
                ParameterName = "@newUser",
                SqlDbType = System.Data.SqlDbType.Int,
                Direction = System.Data.ParameterDirection.Output
            };
            var parameters = new[]
            {
                new SqlParameter("@name",user.name),
                new SqlParameter("@userName",user.userName),
                new SqlParameter("@email",user.email),
                new SqlParameter("@phone",user.phone),
                outputParam
            };
            context.Database.ExecuteSqlRaw(
                "EXEC spaddUser @name , @userName , @email , @phone, @newUser OUTPUT ",
                parameters
                );

            int newuser = (int)outputParam.Value;
            return newuser;
        }
        public bool tranCreate2Users(List<userDto> users)
        {
            using var transaction =

           context.Database.BeginTransaction();
            try
            {
                foreach (var user in users)
                {
                    var outputParam = new SqlParameter()
                    {
                        ParameterName = "@newUser",
                        SqlDbType = System.Data.SqlDbType.Int,
                        Direction = System.Data.ParameterDirection.Output
                    };
                    var parameters = new[]
                    {
                            new SqlParameter("@name",user.name),
                            new SqlParameter("@userName",user.userName),
                            new SqlParameter("@email",user.email),
                            new SqlParameter("@phone",user.phone),
                            outputParam
                      };
                    context.Database.ExecuteSqlRaw(
                    $" EXEC spaddUser @name , @userName , @email , @phone, @newUser OUTPUT ", parameters);


                }
                transaction.Commit();
                return true;
            }
            catch
            {
                transaction.Rollback();
                return false;
            }
        }

        public List<userModel> GetUser()
        {
            return context.users.ToList();
        }
        public List<userDto> GetUserDto()
        {

            return context.users.Select(u => new userDto
            {
                name = u.name,
                userName = u.userName,
                phone = u.phone,
                email = u.email
            }).ToList();
        }

        public void addUser(userModel user)
        {
            context.users.Add(user);
            context.SaveChanges();
        }
        public void addUserDto(userDto user)
        {

            var a = new userModel
            {
                name = user.name,
                userName = user.userName,
                phone = user.phone,
                email = user.email,

            };

            context.users.Add(a);
            context.SaveChanges();



        }

    }

}
    

    

