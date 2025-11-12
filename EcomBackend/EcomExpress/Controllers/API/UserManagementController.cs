using EcomExpress.ApiServices;
using EcomExpress.Model.UserManagement;
using EcomExpress.Model;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EcomExpress.Controllers.API
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserManagementController : ControllerBase
    {
        private IUserManagementService _interfaceUserManagement;

        public UserManagementController(IUserManagementService interfaceUserManagement)
        {
            _interfaceUserManagement = interfaceUserManagement;
        }

        #region USER
       
        [HttpGet("GetUsersList")]
        public ServiceResponse<List<UserModelList>> GetUserList()
        {
            var data = _interfaceUserManagement.GetUserList();
            return data;
        }

        //[Authorize]
        //[HttpGet("GetUserStoresByUserId")]
        //public ServiceResponse<List<VUserCompany>> GetUserStoresByUserId(int userId)
        //{
        //    var data = _interfaceUserManagement.GetUserStoresByUserId(userId);
        //    return data;
        //}

        //[Authorize]
        //[HttpDelete("DeleteUserCompanyById")]
        //public ServiceResponse<bool> DeleteUserCompanyById(int userId, int companyId)
        //{
        //    var data = _interfaceUserManagement.DeleteUserCompanyById(userId, companyId);
        //    return data;
        //}


        [Authorize]
        [HttpPost("SaveUserStore")]
        public ServiceResponse<bool> SaveUserStore(UserStores users)
        {
            var data = _interfaceUserManagement.SaveUserStore(users);
            return data;
        }

        //[Authorize]
        [HttpPost("SaveUsers")]
        public ServiceResponse<User> SaveUsers(UserModel users)
        {
            var data = _interfaceUserManagement.SaveUsers(users);
            return data;
        }

        //
        [HttpGet("DeactivateUserById")]
        public async Task<ServiceResponse<bool>> DeactivateUserById(int userId)
        {
            var data = await _interfaceUserManagement.DeactivateUserById(userId);
            return data;
        }

       //
        [HttpDelete("DeleteUserById")]
        public async Task<ServiceResponse<bool>> DeleteUserById(int userId)
        {
            var data = await _interfaceUserManagement.DeleteUserById(userId);
            return data;
        }

       //
        [HttpDelete("DeleteUserRoleById")]
        public ServiceResponse<bool> DeleteUserRoleById(int userId, int roleId)
        {
            var data = _interfaceUserManagement.DeleteUserRoleById(userId, roleId);
            return data;
        }


      // 
        [HttpGet("ChangePassword")]
        public ServiceResponse<bool> ChangePassword(int? userId, string? oldPassword, string? newPassword)
        {
            var data = _interfaceUserManagement.ChangePassword(userId, oldPassword, newPassword);
            return data;
        }

       //
        [HttpGet("ResetPassword")]
        public ServiceResponse<bool> ResetPassword(int? userId, string? newPassword)
        {
            var data = _interfaceUserManagement.ResetPassword(userId, newPassword);
            return data;
        }

        //[Authorize]
        //[HttpGet("GetUserCompaniesNotAssignedByUserId")]
        //public ServiceResponse<List<Company>> GetUserCompaniesNotAssignedByUserId(int userId)
        //{
        //    var data = _interfaceUserManagement.GetUserCompaniesNotAssignedByUserId(userId);
        //    return data;
        //}

        #endregion

        #region USERMENU
        //[Authorize]
        //[HttpGet("GetUserSubMenuByEmpId")]
        //public ServiceResponse<List<VUserSubMenu>> GetUserSubMenuByEmpId(int empId)
        //{
        //    var data = _interfaceUserManagement.GetUserSubMenuByEmpId(empId);
        //    return data;
        //}


        //http://100.42.177.77:8080/api/Users/GetUserSubMenuByUserId?userId=1
        // 
        [HttpGet("GetUserSubMenuByUserId")]
        public ServiceResponse<List<VUserSubMenu>> GetUserSubMenuByUserId(int userId)
        {
            var data = _interfaceUserManagement.GetUserSubMenuByUserId(userId);
            return data;
        }

        //[Authorize]
        //[HttpGet("GetMainMenuList")]
        //public ServiceResponse<List<MainMenus>> GetMainMenuList()
        //{
        //    var data = _interfaceUserManagement.GetMainMenuList();
        //    return data;
        //}

      // 
        [HttpGet("GetSubMenuList")]
        public ServiceResponse<List<SubMenus>> GetSubMenuList()
        {
            var data = _interfaceUserManagement.GetSubMenuList();
            return data;
        }

       //
        [HttpGet("GetActiveSubMenuList")]
        public ServiceResponse<List<SubMenus>> GetActiveSubMenuList()
        {
            var data = _interfaceUserManagement.GetActiveSubMenuList();
            return data;
        }

        //[Authorize]
        //[HttpPost("SaveMainMenu")]
        //public ServiceResponse<MainMenus> SaveMainMenu(MainMenus mainMenus)
        //{
        //    var data = _interfaceUserManagement.SaveMainMenu(mainMenus);
        //    return data;
        //}

      // 
        [HttpPost("SaveSubMenu")]
        public ServiceResponse<SubMenus> SaveSubMenu(SubMenus subMenu)
        {
            var data = _interfaceUserManagement.SaveSubMenu(subMenu);
            return data;
        }

      // 
        [HttpPost("AssignSubMenuToRole")]
        public ServiceResponse<bool> AssignSubMenuToRole(SubMenuRolesModel subMenu)
        {

            var data = _interfaceUserManagement.AssignSubMenuToRole(subMenu);
            return data;

        }

     //  
        [HttpPost("AssignUserRole")]
        public ServiceResponse<UserRole> AssignUserRole(UserRole usersRole)
        {
            var data = _interfaceUserManagement.AssignUserRole(usersRole);
            return data;
        }

    //   
        [HttpGet("GetAssignedRolesList")]
        public ServiceResponse<List<VUserRole>> GetAssignedRolesList(int appId)
        {
            var data = _interfaceUserManagement.GetAssignedRolesList(appId);
            return data;
        }

      // 
        [HttpGet("GetAssignedRolesByEmpId")]
        public ServiceResponse<List<VUserRole>> GetAssignedRolesByEmpId(int? userId)
        {
            var data = _interfaceUserManagement.GetAssignedRolesByEmpId(userId);
            return data;
        }

      // 
        [HttpGet("GetSubMenuAssignedToRoleId")]
        public ServiceResponse<List<VSubMenuRole>> GetSubMenuAssignedToRoleId(int roleId)
        {
            var data = _interfaceUserManagement.GetSubMenuAssignedToRoleId(roleId);
            return data;
        }

     //  
        [HttpGet("GetSubMenuNotAssignedToRoleId")]
        public ServiceResponse<List<VSubMenuRole>> GetSubMenuNotAssignedToRoleId(int roleId)
        {
            var data = _interfaceUserManagement.GetSubMenuNotAssignedToRoleId(roleId);
            return data;
        }
        #endregion

        #region ROLE
     //  
        [HttpGet("GetRoleList")]
        public ServiceResponse<List<Roles>> GetRoleList()
        {
            var data = _interfaceUserManagement.GetRoleList();
            return data;
        }

     //  
        [HttpGet("GetRoleById")]
        public ServiceResponse<Roles> GetRoleById(int id)
        {
            var data = _interfaceUserManagement.GetRoleById(id);
            return data;
        }

    //   
        [HttpDelete("DeleteRoleById")]
        public ServiceResponse<bool> DeleteRoleById(int roleId)
        {
            var data = _interfaceUserManagement.DeleteRoleById(roleId);
            return data;
        }

       
        [HttpDelete("DeleteSubMenuById")]
        public ServiceResponse<bool> DeleteSubMenuById(int submenuId)
        {
            var data = _interfaceUserManagement.DeleteSubMenuById(submenuId);
            return data;
        }

       
        [HttpDelete("DeleteSubMenuByRoleId")]
        public ServiceResponse<bool> DeleteSubMenuByRoleId(int subMenuId, int roleId)
        {
            var data = _interfaceUserManagement.DeleteSubMenuByRoleId(subMenuId, roleId);
            return data;
        }


       
        [HttpPost("SaveRole")]
        public ServiceResponse<Roles> SaveRole(Roles role)
        {
            var data = _interfaceUserManagement.SaveRole(role);
            return data;
        }


        #endregion

        #region GET USER LOGIN LOGS
       
        [HttpGet("GetUserLoginLogsByUserId")]
        public ServiceResponse<List<VLoginLog>> GetUserLoginLogsByUserId(int userId, string startDate, string endDate)
        {
            var data = _interfaceUserManagement.GetUserLoginLogsByUserId(userId, startDate, endDate);
            return data;
        }

       
        [HttpGet("GetUserLoginLogsList")]
        public ServiceResponse<List<VLoginLog>> GetUserLoginLogsList(string startDate, string endDate)
        {
            var data = _interfaceUserManagement.GetUserLoginLogsList(startDate, endDate);
            return data;
        }

        #endregion

    }
}
