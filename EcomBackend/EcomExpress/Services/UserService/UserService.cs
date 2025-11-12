using EcomExpress.Model;
using EcomExpress.Model.UserManagement;
using EcomExpress.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;


namespace EcomExpress.Services
{
    public class UserService //: IUserService
    {
        private readonly AppSettings _appSettings;
        private readonly ApplicationDbContext db;
        private readonly IHttpContextAccessor _httpContextAccessor;


        public UserService(IOptions<AppSettings> appSettings, ApplicationDbContext _db, IHttpContextAccessor httpContextAccessor)
        {
            _appSettings = appSettings.Value;
            db = _db;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task<AuthenticateResponse?> Authenticate(AuthenticateRequest model)
        {
            //var user = await db.VUser
            //    .SingleOrDefaultAsync(x => x.UserName == model.Username && x.PasswordHash == model.Password
            //    && x.IsActive=="Y");

            var data = "select * from vuser " +
                       "where UserName='" + model.Username + "' and passwordHash='" +
                       model.Password + "' " +
                       " and IsActive='Y' and IsMainRole='Y'";

            var user = db.Database.SqlQueryRaw<VUser>(data).FirstOrDefault();

            // return null if user not found
            if (user == null) return null;

            // authentication successful so generate jwt token
            var token = await generateJwtToken(user);
            var userStores = db.UserStores.Where(x => x.UserId == user.UserId).ToList();

           // RecordLoginLog(user.UserId);

            var builder = WebApplication.CreateBuilder();
            var app = builder.Build();
            string version = builder.Configuration["version"];

            return new AuthenticateResponse(user, token, null, version);

        }

        //private void RecordLoginLog(int userId)
        //{

        //    // Get IP address from the current HTTP request
        //    string ipAddress = _httpContextAccessor.HttpContext?.Connection?.RemoteIpAddress?.ToString();

        //    // If IP address is localhost/IPv6, try to get the IPv4 address
        //    if (string.IsNullOrEmpty(ipAddress) || ipAddress == "::1")
        //    {
        //        ipAddress = "127.0.0.1";
        //    }

        //    var loginLog = new LoginLog
        //    {
        //        UserID = userId,
        //        IPAddress = ipAddress,
        //        LoginTime = DateTime.Now
        //    };

        //    db.LoginLogs.Add(loginLog);
        //    db.SaveChanges();
        //}

        public async Task<IEnumerable<User>> GetAll()
        {
            return await db.Users.Where(x => x.IsActive == "Y").ToListAsync();
        }

        public async Task<User?> GetById(int id)
        {
            return await db.Users.FirstOrDefaultAsync(x => x.UserId == id);
        }

        public async Task<User?> AddAndUpdateUser(User userObj)
        {
            bool isSuccess = false;
            if (userObj.UserId > 0)
            {
                var obj = await db.Users.FirstOrDefaultAsync(c => c.UserId == userObj.UserId);
                if (obj != null)
                {
                    // obj.Address = userObj.Address;
                    obj.FirstName = userObj.FirstName;
                    obj.LastName = userObj.LastName;
                    db.Users.Update(obj);
                    isSuccess = await db.SaveChangesAsync() > 0;
                }
            }
            else
            {
                await db.Users.AddAsync(userObj);
                isSuccess = await db.SaveChangesAsync() > 0;
            }

            return isSuccess ? userObj : null;
        }
        // helper methods
        private async Task<string> generateJwtToken(VUser user)
        {
            //Generate token that is valid for 1 days
            var tokenHandler = new JwtSecurityTokenHandler();
            var token = await Task.Run(() =>
            {

                var key = Encoding.ASCII.GetBytes(_appSettings.Secret);
                var tokenDescriptor = new SecurityTokenDescriptor
                {
                    Subject = new ClaimsIdentity(new[] { new Claim("userId", user.UserId.ToString()) }),
                    Expires = DateTime.UtcNow.AddDays(1),
                    SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
                };
                return tokenHandler.CreateToken(tokenDescriptor);
            });

            return tokenHandler.WriteToken(token);
        }
    }
}
