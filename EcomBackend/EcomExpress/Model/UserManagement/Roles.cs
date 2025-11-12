using System.ComponentModel.DataAnnotations;

namespace EcomExpress.Model.UserManagement
{
    public class Roles
    {
        [Key]
        public int? RoleId { get; set; }
        public string? RoleName { get; set; }
        public string? DefaultUrl { get; set; }
        public string? Description { get; set; }
        public string? Enabled { get; set; }
        public int? CreatedBy { get; set; }
        public DateTime? CreatedOn { get; set; }
        public int? LastUpdatedBy { get; set; }
        public DateTime? LastUpdatedOn { get; set; }
    }
}
