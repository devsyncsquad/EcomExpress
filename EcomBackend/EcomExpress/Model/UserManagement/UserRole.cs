using System.ComponentModel.DataAnnotations;

namespace EcomExpress.Model.UserManagement
{
    public class UserRole
    {
        [Key]
        public int? UserRoleId { get; set; }

        public int? UserId { get; set; }
        public int? RoleId { get; set; }
        public string? IsMainRole { get; set; }
        public DateTime? CreatedOn { get; set; }
        public int? CreatedBy { get; set; }
        public DateTime? UpdatedOn { get; set; }
        public int? UpdatedBy { get; set; }
        public string? Enabled { get; set; }
        public string? ShowAllOrders { get; set; }
        //public string? CanTamper { get; set; }
        //public string? CanMask { get; set; }

    }
}
