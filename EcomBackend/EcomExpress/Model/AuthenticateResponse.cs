using EcomExpress.Model.UserManagement;

namespace EcomExpress.Model
{
    public class AuthenticateResponse
    {
        public int UserId { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? Username { get; set; }
        public string? DefaultUrl { get; set; }
        public string? Token { get; set; }
        public int? EmpId { get; set; }
        public List<VUserStore> StoreList { get; set; }
        public string? ApplicationVersion { get; set; }
        public string? CanView { get; set; }
        public string? CanEdit { get; set; }
        public string? CanDelete { get; set; }
        public string? CanCreate { get; set; }




        public AuthenticateResponse(VUser? user, string? token, List<VUserStore> storeList, string version)
        {
            UserId = user.UserId;
            FirstName = user.FirstName;
            LastName = user.LastName;
            Username = user.UserName;
            Token = token;
            EmpId = user.EmpId;
            StoreList = storeList;
            ApplicationVersion = version;
            DefaultUrl = user.DefaultUrl;
            //CanTamper=user.CanTamper;
           // CanMask=user.CanMask;
            
        }


    }
}





