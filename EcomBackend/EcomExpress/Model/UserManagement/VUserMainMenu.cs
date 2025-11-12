using System.ComponentModel.DataAnnotations;


namespace EcomExpress.Model.UserManagement
{
    public class VUserMainMenu
    {
        public int EmpId { get; set; }
        //public int RoleId { get; set; }
        public string? MainIcon { get; set; }
        [Key]
        public int? MainMenuId { get; set; }
        public int? MainMenuOrderNo { get; set; }
        public string? MainMenuDesc { get; set; }
        public string? DefaultUrl { get; set; }

        public List<VUserSubMenu> SubMenus { get; set; } = new List<VUserSubMenu>();

    }
}
