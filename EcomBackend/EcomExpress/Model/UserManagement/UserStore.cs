using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace EcomExpress.Model.UserManagement
{
    public class UserStores
    {
            [Key]
            public int? UserStoreId { get; set; }
            public int? UserId { get; set; }
            public int? StoreId { get; set; }
            public int? CreatedBy { get; set; }
            public DateTime? CreatedOn { get; set; }
            public string? Enabled { get; set; }
     }

    public class VUserStore
    {
        [Key]
        public int? UserStoreId { get; set; }
        public int? UserId { get; set; }
        public int? StoreId { get; set; }
        public string? StoreName { get; set; }
        public int? CreatedBy { get; set; }
        public DateTime? CreatedOn { get; set; }
        public string? Enabled { get; set; }
    }

    public class UserStoreModel
    {
        [Key]
       
        public int? UserId { get; set; }
        public int? StoreId { get; set; }
       
    }
}


