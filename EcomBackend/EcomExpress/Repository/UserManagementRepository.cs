
using EcomExpress.Model;

using EcomExpress.Model.UserManagement;
using EcomExpress.ApiServices;
using EcomExpress.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Data;
using EcomExpress.Model;
using EcomExpress.Model.Stores;
using Microsoft.AspNetCore.Identity;

namespace EcomExpress.Repository
{
    public class UserManagementRepository : IUserManagementService, IDisposable
    {
        private ApplicationDbContext _context;
        private bool _disposed = false;

        public UserManagementRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public void Dispose()
        {
            if (!_disposed)
            {
                _context.Dispose();  // Dispose of the database context
                _disposed = true;
                GC.SuppressFinalize(this);
            }
        }
        ~UserManagementRepository()
        {
            Dispose();
        }

        #region ROLE MANAGEMENT

        //GetRoleList , GetRoleById, Save/Update Role, DeleteRoleById,

        public ServiceResponse<List<Roles>> GetRoleList()
        {
            var role = _context.Roles.ToList();
            var DataFound = role.Count();
            var message = "Data Found Successfully";
            if (DataFound == 0)
            {
                message = "Data not found";
            }

            return new ServiceResponse<List<Roles>>
            {
                Message = message,
                Result = role,
                Success = DataFound > 0

            };
        }

        public ServiceResponse<Roles> GetRoleById(int id)
        {
            var role = _context.Roles.FirstOrDefault(x => x.RoleId == id);
            return new ServiceResponse<Roles>
            {
                Success = true,
                Result = role,
                Message = ""
            };
        }

        public ServiceResponse<Roles> SaveRole(Roles role)
        {
            int isSuccess = 0;
            if (role.RoleId == 0)
            {
                role.RoleId = null;
                _context.Roles.Add(role);
                isSuccess = _context.SaveChanges();

                //Adding the defulat url to user by default
                string qry = "Select * from submenus where link='" + role.DefaultUrl + "'";
                var data = _context.Database.SqlQueryRaw<SubMenus>(qry).FirstOrDefault();
                if (data != null)
                {
                    var userRole = new SubMenuRoles
                    {
                        RoleId = (int)role.RoleId,
                        SubMenuId = (int)data.SubMenuId
                    };
                    _context.Add(userRole);
                    isSuccess = isSuccess + _context.SaveChanges();
                }
            }
            else if (role.RoleId > 0)
            {
                var roleInfo = _context.Roles.FirstOrDefault(x => x.RoleId == role.RoleId);
                if (roleInfo != null)
                {
                    roleInfo.RoleName = role.RoleName;
                    roleInfo.Description = role.Description;
                    roleInfo.Enabled = role.Enabled;
                    roleInfo.DefaultUrl = role.DefaultUrl;
                    isSuccess = _context.SaveChanges();
                }
            }

            var rfq = _context.Roles.FirstOrDefault(x => x.RoleId == role.RoleId);

            string message = "Data Saved Successfully";
            if (isSuccess == 0) message = "Data cannot be saved due to some error";

            return new ServiceResponse<Roles>()
            {
                Message = message,
                Success = true,
                Result = rfq
            };
        }

        public ServiceResponse<bool> DeleteRoleById(int roleId)
        {
            int isSaveChanges = 0;
            var role = _context.Roles.FirstOrDefault(x => x.RoleId == roleId);
            if (role != null)
            {
                try
                {
                    _context.Roles.Remove(role);
                    isSaveChanges = _context.SaveChanges();
                }
                catch (Exception ex)
                {
                    return new ServiceResponse<bool>()
                    {
                        Message = "Error! Cannot delete Role as it is associated with sub menu ",
                        Success = false,
                        Result = false
                    };
                }
            }

            return new ServiceResponse<bool>()
            {
                Message = isSaveChanges == 1 ? "Data Deleted Successfully" : "Error! deleting user because user dose not exists",
                Success = isSaveChanges == 1 ? true : false,
                Result = isSaveChanges == 1 ? true : false
            };
        }

        #endregion

        #region SubMenu

        public ServiceResponse<List<VUserSubMenu>> GetUserSubMenuByUserId(int userId)
        {
            FormattableString qrySubMenu = $"select * from VUserSubMenu where UserId={userId} order by OrderNo";
            var subMenu = _context.Database
                .SqlQuery<VUserSubMenu>(qrySubMenu).ToList();

            return new ServiceResponse<List<VUserSubMenu>>()
            {
                Message = "",
                Result = subMenu,
                Success = true
            };
        }

       public ServiceResponse<List<SubMenus>> GetSubMenuList()
        {
            var menu = _context.SubMenus.ToList();
            return new ServiceResponse<List<SubMenus>>()
            {
                Message = "",
                Result = menu,
                Success = true
            };
        }

        public ServiceResponse<List<SubMenus>> GetActiveSubMenuList()
        {
            var menu = _context.SubMenus.Where(x => x.Enabled == "Y").ToList();
            return new ServiceResponse<List<SubMenus>>()
            {
                Message = "",
                Result = menu,
                Success = true
            };
        }

        public ServiceResponse<SubMenus> SaveSubMenu(SubMenus subMenu)
        {
            int isSuccess = 0;
            if (subMenu.SubMenuId == 0)
            {
                subMenu.SubMenuId = null;
                subMenu.CreatedOn = DateTime.Now;
                _context.SubMenus.Add(subMenu);
                isSuccess = _context.SaveChanges();
            }
            else if (subMenu.SubMenuId > 0)
            {
                var data = _context.SubMenus.FirstOrDefault(x => x.SubMenuId == subMenu.SubMenuId);
                if (data != null)
                {
                    data.SubMenuDesc = subMenu.SubMenuDesc;
                    data.Link = subMenu.Link;
                    data.Icon = subMenu.Icon;
                    data.OrderNo = subMenu.OrderNo;
                    data.Enabled = subMenu.Enabled;
                    data.LastUpdatedBy = subMenu.LastUpdatedBy;
                    data.LastUpdatedOn = DateTime.Now;
                    isSuccess = _context.SaveChanges();
                }
            }

            var menu = _context.SubMenus.FirstOrDefault(x => x.SubMenuId == subMenu.SubMenuId);

            return new ServiceResponse<SubMenus>
            {
                Message = "Data Saved Successfully",
                Success = isSuccess == 1,
                Result = menu
            };
        }

        public ServiceResponse<bool> AssignSubMenuToRole(SubMenuRolesModel subMenu)
        {
            int isSuccess = 0;
            if (subMenu.SubMenuId.Length > 0)
            {
                for (int i = 0; i < subMenu.SubMenuId.Length; i++)
                {
                    var subM = new SubMenuRoles()
                    {
                        SubMenuRoleId = null,
                        SubMenuId = subMenu.SubMenuId[i],
                        RoleId = subMenu.RoleId
                    };

                    _context.SubMenuRoles.Add(subM);
                    isSuccess = isSuccess + _context.SaveChanges();
                }
            }

            return new ServiceResponse<bool>
            {
                Message = "Data Saved Successfully",
                Success = isSuccess >= 1,
                Result = isSuccess >= 1
            };
        }

        public ServiceResponse<bool> DeleteSubMenuById(int subMenuId)
        {
            int isSaveChanges = 0;
            var data = _context.SubMenus.FirstOrDefault(x => x.SubMenuId == subMenuId);
            if (data != null)
            {
                _context.SubMenus.Remove(data);
                isSaveChanges = _context.SaveChanges();
            }

            return new ServiceResponse<bool>()
            {
                Message = "",
                Result = isSaveChanges == 1,
                Success = isSaveChanges == 1

            };
        }

        #endregion

        #region RoleAndSumMenuAssignment

        public ServiceResponse<UserRole> AssignUserRole(UserRole usersRole)
        {

            int isSuccess = 0;

            if (usersRole.UserRoleId == 0)
            {
                var checkRole =
                    _context.UserRole.Where(x => x.UserId == usersRole.UserId);

                if (checkRole.Any())
                {
                    string message = "Users are allowed one role at a time. Delete the existing role to assign another.";
                    return new ServiceResponse<UserRole>
                    {
                        Message = message,
                        Success = false,
                        Result = null
                    };
                }

                if (usersRole.UserRoleId == 0)
                {
                    usersRole.UserRoleId = null;
                    _context.UserRole.Add(usersRole);
                    isSuccess = _context.SaveChanges();
                }
            }

            if (usersRole.UserRoleId > 0)
            {
                var data = _context.UserRole.FirstOrDefault(x => x.UserRoleId == usersRole.UserRoleId);
                if (data != null)
                {
                    data.RoleId = usersRole.RoleId;
                    data.Enabled = usersRole.Enabled;
                    data.IsMainRole = usersRole.IsMainRole;
                    data.UpdatedBy = usersRole.UpdatedBy;
                    data.UpdatedOn = usersRole.UpdatedOn;
                   // data.CanMask=usersRole.CanMask;
                   // data.CanTamper = usersRole.CanTamper;
                    isSuccess = _context.SaveChanges();
                }
            }

            var menu = _context.UserRole.FirstOrDefault(x => x.UserRoleId == usersRole.UserRoleId);

            return new ServiceResponse<UserRole>
            {
                Message = "Data Saved Successfully",
                Success = true,
                Result = menu
            };
        }

        public ServiceResponse<List<VUserRole>> GetAssignedRolesList(int companyId)
        {
            var user = _context.VUserRole.Where(x => x.CompanyId == companyId).ToList();
            var DataFound = user.Count();
            var message = "Data Found Successfully";
            if (DataFound == 0)
            {
                message = "Data not found";
            }

            return new ServiceResponse<List<VUserRole>>
            {
                Message = message,
                Result = user,
                Success = DataFound > 0

            };
        }

        public ServiceResponse<List<VUserRole>> GetAssignedRolesByEmpId(int? userId)
        {
            //var user = _context.VUserRole.Where(x => x.UserId == userId).ToList();
            string qry = "Select * from VUserRole where UserId=" + userId;

            var user = _context.Database.SqlQueryRaw<VUserRole>(qry).ToList();

            var DataFound = user.Count();
            var message = "Data Found Successfully";
            if (DataFound == 0)
            {
                message = "Data not found";
            }

            return new ServiceResponse<List<VUserRole>>
            {
                Message = message,
                Result = user,
                Success = DataFound > 0

            };
        }

        public ServiceResponse<List<VSubMenuRole>> GetSubMenuAssignedToRoleId(int roleId)
        {
            FormattableString strQry = $"select * from VSubMenus where submenuId in (Select SubMenuId from SubMenuRoles where RoleId={roleId})";

            var user = _context.Database.SqlQuery<VSubMenuRole>(strQry);

            return new ServiceResponse<List<VSubMenuRole>>()
            {
                Message = "",
                Result = user.ToList(),
                Success = true
            };

        }

        public ServiceResponse<List<VSubMenuRole>> GetSubMenuNotAssignedToRoleId(int roleId)
        {
            FormattableString strQry = $"select * from VSubMenus where submenuId not in (Select SubMenuId from SubMenuRoles where RoleId={roleId})";

            var user = _context.Database.SqlQuery<VSubMenuRole>(strQry);

            return new ServiceResponse<List<VSubMenuRole>>()
            {
                Message = "",
                Result = user.ToList(),
                Success = true
            };

        }

        public ServiceResponse<bool> DeleteSubMenuByRoleId(int subMenuId, int roleId)
        {

            var data = _context.SubMenuRoles.FirstOrDefault(x => x.RoleId == roleId && x.SubMenuId == subMenuId);
            if (data == null) return new ServiceResponse<bool>
            {
                Message = "No such data found in database",
                Result = false,
                Success = false
            };

            _context.SubMenuRoles.Remove(data);
            int isSaveChanges = _context.SaveChanges();

            return new ServiceResponse<bool>
            {
                Message = isSaveChanges == 1 ? "Data Deleted Successfully" : "Error Deleting data",
                Result = isSaveChanges == 1,
                Success = isSaveChanges == 1
            };
        }

        #endregion

        #region UserManagement

       

        public ServiceResponse<List<UserModelList>> GetUserList()
        {
            string qry = $"SELECT * FROM VUser";

            // Get raw user data from view
            var users = _context.Database.SqlQueryRaw<User>(qry).ToList();

            var message = users.Count > 0 ? "Data Found Successfully" : "Data Not Found";

            // Prepare the list of UserModel
            List<UserModelList> userModelList = new List<UserModelList>();

            foreach (var user in users)
            {
                var userModel = new UserModelList
                {
                    UserId = user.UserId,
                    UserName = user.UserName,
                    PasswordHash = user.PasswordHash,
                    FirstName = user.FirstName,
                    LastName = user.LastName,
                    Email = user.Email,
                    IsActive = user.IsActive,
                    CreatedBy = user.CreatedBy,
                    CreatedOn = user.CreatedOn,
                    LastUpdatedBy = user.LastUpdatedBy,
                    LastUpdatedOn = user.LastUpdatedOn,
                    UserStoreList = _context.UserStores.Where(x => x.UserId == user.UserId && x.Enabled == "Y").Select(x => x.StoreId ).ToList()
                };

                //userModel.UserStoreList = new List<UserStoreModel>();

                //string qry1= "Select * from UserStore where Enabled='Y' and UserId=" + user.UserId;

                

                userModelList.Add(userModel);
            }

            return new ServiceResponse<List<UserModelList>>
            {
                Message = message,
                Result = userModelList,
                Success = users.Count > 0
            };
        }



        public ServiceResponse<List<Store>> GetUserCompaniesNotAssignedByUserId(int userId)
        {
            string qry = "select * from Stores where StoreId not in " +
                "(Select CompanyId from UserCompanies where userID=" + userId + ")";

            var data = _context.Database.SqlQueryRaw<Store>(qry).ToList();

            return new ServiceResponse<List<Store>>()
            {
                Message = data.Count > 0 ? "Data Found" : "No Data found",
                Result = data,
                Success = data.Count() > 0
            };
        }

        public ServiceResponse<bool> DeleteUserRoleById(int userId, int roleId)
        {
            int isSaveChanges = 0;
            var userRole = _context.UserRole
                .FirstOrDefault(x => x.UserId == userId && x.RoleId == roleId);
            if (userRole != null)
            {
                _context.UserRole.Remove(userRole);
                isSaveChanges = _context.SaveChanges();

                return new ServiceResponse<bool>()
                {
                    Message = "Data Deleted Successfully",
                    Result = isSaveChanges == 1,
                    Success = isSaveChanges == 1
                };
            }

            return new ServiceResponse<bool>()
            {
                Message = "No data found to delete",
                Result = isSaveChanges == 1,
                Success = isSaveChanges == 1
            };
        }

        public ServiceResponse<bool> SaveUserStore(UserStores users)
        {
            int isSuccess = 0;

            var data = _context.UserStores.Where(x => x.UserId == users.UserId && x.StoreId == users.StoreId);

            if (data.Any())
            {
                return new ServiceResponse<bool>
                {
                    Message = "Error! Cannot Save the company as that is already attached with User",
                    Success = isSuccess == 1,
                    Result = isSuccess == 1
                };
            }

            users.UserStoreId = null;
            users.Enabled = "Y";
            _context.UserStores.Add(users);
            isSuccess = _context.SaveChanges();

            return new ServiceResponse<bool>
            {
                Message = "Data Saved Successfully",
                Success = isSuccess == 1,
                Result = isSuccess == 1
            };
        }

        public ServiceResponse<User> SaveUsers(UserModel users)
        {
            int isSuccess = 0;
            if (users.UserId == 0)
            {
                User usersModel = new User()
                {
                    //UserId = users.UserId,
                    UserName = users.UserName,
                    PasswordHash = users.PasswordHash,
                    FirstName = users.FirstName,
                    LastName = users.LastName,
                    Email = users.Email,
                    IsActive = users.IsActive,
                    CreatedBy = users.CreatedBy,
                    CreatedOn = users.CreatedOn,
                    LastUpdatedBy = users.LastUpdatedBy,
                    LastUpdatedOn = users.LastUpdatedOn
                };
                
                _context.Users.Add(usersModel);
                isSuccess = _context.SaveChanges();

                for (int i = 0; i < users.UserStoreList.Count; i++)
                {
                    UserStores uc = new UserStores()
                    {
                        UserId = usersModel.UserId,
                        StoreId = users.UserStoreList[i],
                        CreatedBy = users.CreatedBy,
                        CreatedOn = DateTime.Now,
                        Enabled = "Y"
                    };

                    _context.UserStores.Add(uc);
                    _context.SaveChanges();
                }

                users.UserId = usersModel.UserId;

            }
            else if (users.UserId > 0)
            {
                var data = _context.Users.FirstOrDefault(x => x.UserId == users.UserId);
                if (data != null)
                {
                    data.UserName = users.UserName;
                    data.PasswordHash = users.PasswordHash;
                    data.FirstName = users.FirstName;
                    data.LastName = users.LastName;
                    data.Email = users.Email;
                    data.IsActive = users.IsActive;
                    data.LastUpdatedBy = users.LastUpdatedBy;
                    data.LastUpdatedOn = DateTime.Now;

                    isSuccess = _context.SaveChanges();

                    var store = _context.UserStores.Where(x => x.UserId == users.UserId);
                    foreach (var item in store)
                    {
                        item.Enabled = "N";
                        _context.SaveChanges();
                    }

                    for (int i = 0; i < users.UserStoreList.Count; i++)
                    {
                        UserStores uc = new UserStores()
                        {
                            UserId = users.UserId,
                            StoreId = users.UserStoreList[i],
                            CreatedBy = users.CreatedBy,
                            CreatedOn = DateTime.Now,
                            Enabled = "Y"
                        };

                        _context.UserStores.Add(uc);
                        _context.SaveChanges();
                    }

                }
            }
            var userData = _context.Users.FirstOrDefault(x => x.UserId == users.UserId);

            return new ServiceResponse<User>
            {
                Message = "Data Saved Successfully",
                Success = isSuccess == 1,
                Result = userData
            };
        }

        public async Task<ServiceResponse<bool>> DeactivateUserById(int userId)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.UserId == userId);

            if (user == null)
            {
                return new ServiceResponse<bool>
                {
                    Message = "User not found.",
                    Result = false,
                    Success = false
                };
            }
            user.IsActive = "N";
            var isChanges = await _context.SaveChangesAsync();

            return new ServiceResponse<bool>
            {
                Message = isChanges > 0 ? "User deactivated successfully." : "User couldn't be deactivated",
                Result = true,
                Success = true
            };
        }

        public async Task<ServiceResponse<bool>> DeleteUserById(int userId)
        {
            int isSaveChanges = 0;
            var user = await _context.Users.FirstOrDefaultAsync(u => u.UserId == userId);

            if (user == null)
            {
                return new ServiceResponse<bool>
                {
                    Message = "User not found.",
                    Result = false,
                    Success = false
                };
            }

            _context.Users.Remove(user);
            isSaveChanges = _context.SaveChanges();
            return new ServiceResponse<bool>
            {
                Message = isSaveChanges > 0 ? "User deleted successfully." : "User couldn't be deleted",
                Result = true,
                Success = true
            };


            //string qry = "Select *  from VehicleAlarm where ProcessedBy =" + userId;
            //var data = _context.Database.SqlQueryRaw<VehicleAlarm>(qry).ToList();

            //if (data.Any())
            //{
            //    user.IsActive = "N";
            //    var isChanges = await _context.SaveChangesAsync();

            //    return new ServiceResponse<bool>
            //    {
            //        Message = "This user is marked as disabled because there is some data saved against this user.",
            //        Result = true,
            //        Success = true
            //    };
            //}
            //else
            //{
            //    _context.Users.Remove(user);
            //    isSaveChanges = _context.SaveChanges();
            //    return new ServiceResponse<bool>
            //    {
            //        Message = isSaveChanges > 0 ? "User deleted successfully." : "User couldn't be deleted",
            //        Result = true,
            //        Success = true
            //    };
            //}
        }
        public ServiceResponse<bool> ChangePassword(int? userId, string? oldPassword, string? newPassword)
        {
            int isSuccess = 0;

            var data = _context.Users.FirstOrDefault(x => x.UserId == userId && x.PasswordHash == oldPassword);
            if (data == null)
            {
                return new ServiceResponse<bool>()
                {
                    Message = "User does not exists or old password does not match",
                    Result = isSuccess == 1,
                    Success = isSuccess == 1
                };
            }

            data.PasswordHash = newPassword;
            isSuccess = _context.SaveChanges();

            return new ServiceResponse<bool>()
            {
                Message = "Password Changed Successfully",
                Result = isSuccess == 1,
                Success = isSuccess == 1
            };

        }

        public ServiceResponse<bool> ResetPassword(int? userId, string? newPassword)
        {
            int isSuccess = 0;

            var data = _context.Users.FirstOrDefault(x => x.UserId == userId);
            if (data == null)
            {
                return new ServiceResponse<bool>()
                {
                    Message = "User does not exists or old password does not match",
                    Result = isSuccess == 1,
                    Success = isSuccess == 1
                };
            }

            data.PasswordHash = newPassword;
            isSuccess = _context.SaveChanges();

            return new ServiceResponse<bool>()
            {
                Message = "Password is reset Successfully",
                Result = true,
                Success = true
            };
        }

        #endregion

        public ServiceResponse<List<VLoginLog>> GetUserLoginLogsByUserId(int userId, string startDate, string endDate)
        {
            string userClause = "And UserID = " + userId;
            if (userId == 0)
            {
                userClause = "";
            }

            string qry = "Select * from VLoginLog where LoginTime between '" + startDate + "' and '" + endDate + "'" + userClause;
            var data = _context.Database.SqlQueryRaw<VLoginLog>(qry).ToList();
            return new ServiceResponse<List<VLoginLog>>
            {
                Message = "",
                Result = data,
                Success = true
            };
        }

        [HttpGet("GetUserLoginLogsList")]
        public ServiceResponse<List<VLoginLog>> GetUserLoginLogsList(string startDate, string endDate)
        {
            string qry = "Select * from VLoginLog where LoginTime between '" + startDate + "' and '" + endDate + "'";
            var data = _context.Database.SqlQueryRaw<VLoginLog>(qry).ToList();
            return new ServiceResponse<List<VLoginLog>>
            {
                Message = "",
                Result = data,
                Success = true
            };
        }

    }
}
