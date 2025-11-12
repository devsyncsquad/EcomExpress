using EcomExpress.Model;
using EcomExpress.Model.Stores;
using EcomExpress.Model.UserManagement;


namespace EcomExpress.ApiServices
{
    public interface IUserManagementService
    {
        public ServiceResponse<List<VUserSubMenu>> GetUserSubMenuByUserId(int userId);
        public ServiceResponse<List<SubMenus>> GetSubMenuList();
        public ServiceResponse<List<SubMenus>> GetActiveSubMenuList();
        public ServiceResponse<SubMenus> SaveSubMenu(SubMenus subMenu);
        public ServiceResponse<List<Roles>> GetRoleList();
        public ServiceResponse<Roles> GetRoleById(int id);
        public ServiceResponse<Roles> SaveRole(Roles role);
        public ServiceResponse<UserRole> AssignUserRole(UserRole usersRole);
        public ServiceResponse<bool> AssignSubMenuToRole(SubMenuRolesModel subMenu);
        public ServiceResponse<List<VUserRole>> GetAssignedRolesList(int companyId);

        public ServiceResponse<bool> SaveUserStore(UserStores users);
        public ServiceResponse<List<VUserRole>> GetAssignedRolesByEmpId(int? userId);
        public ServiceResponse<bool> DeleteRoleById(int roleId);
        public ServiceResponse<List<UserModelList>> GetUserList();
        //public ServiceResponse<List<VUserCompany>> GetUserCompaniesByUserId(int userId);

        //public ServiceResponse<bool> DeleteUserCompanyById(int userId, int companyId);

        public ServiceResponse<bool> DeleteUserRoleById(int userId, int roleId);
        public Task<ServiceResponse<bool>> DeactivateUserById(int userId);
        public Task<ServiceResponse<bool>> DeleteUserById(int userId);

        public ServiceResponse<User> SaveUsers(UserModel users);

        public ServiceResponse<List<VSubMenuRole>> GetSubMenuAssignedToRoleId(int roleId);
        public ServiceResponse<List<VSubMenuRole>> GetSubMenuNotAssignedToRoleId(int roleId);

        public ServiceResponse<bool> DeleteSubMenuById(int subMenuId);

        public ServiceResponse<bool> DeleteSubMenuByRoleId(int subMenuId, int roleId);

        public ServiceResponse<bool> ChangePassword(int? userId, string? oldPassword, string? newPassword);

        public ServiceResponse<bool> ResetPassword(int? userId, string? newPassword);

        public ServiceResponse<List<Store>> GetUserCompaniesNotAssignedByUserId(int userId);

        public ServiceResponse<List<VLoginLog>> GetUserLoginLogsByUserId(int userId, string startDate, string endDate);

        public ServiceResponse<List<VLoginLog>> GetUserLoginLogsList(string startDate, string endDate);
    }
}
