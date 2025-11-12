using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using EcomExpress.Model.UserManagement;
using EcomExpress.Repository;
using EcomExpress.ApiServices;
using EcomExpress.Model;
using EcomExpress.Services;

namespace EcomExpress.Controllers.API
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private IUserService _userService;
      

        public UsersController(IUserService userService)
        {
            _userService = userService;

        }

        [HttpPost("authenticate")]
        public async Task<IActionResult> Authenticate(AuthenticateRequest model)
        {
            var response = await _userService.Authenticate(model);

            if (response == null)
                return BadRequest(new { message = "Username or password is incorrect or user might not be active" });

            return Ok(response);
        }


    }
}
