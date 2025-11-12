using EcomExpress.Model;
using EcomExpress.Model.UserManagement;

namespace EcomExpress.Services
{
    public interface IUserService
    {
        Task<AuthenticateResponse?> Authenticate(AuthenticateRequest model);

        //public ServiceResponse<List<VUser>> GetUserList();
        //Task<IEnumerable<User>> GetAll();
        //Task<User?> GetById(int id);
        //Task<User?> AddAndUpdateUser(User userObj);
    }
}
