using System.ComponentModel;

namespace EcomExpress.Model
{
    //public class AuthenticateRequest
    //{
    //    [DefaultValue("System")]
    //    public required string Username { get; set; }

    //    [DefaultValue("System")]
    //    public required string Password { get; set; }

    //    [DefaultValue("1")]
    //    public int EmpId { get; set; }
    //}
    public class AuthenticateRequest
    {
        [DefaultValue("System")]
        public required string Username { get; set; }

        [DefaultValue("System")]
        public required string Password { get; set; }


    }

}



