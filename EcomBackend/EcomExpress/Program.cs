using EcomExpress.Data;
using EcomExpress.Interface;
using EcomExpress.Repository;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using EcomExpress.Model;
using EcomExpress.Repository;
using EcomExpress.ApiServices;
using EcomExpress.Services;

var builder = WebApplication.CreateBuilder(args);

// Configure database connection
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"))
);

builder.Services.AddScoped<UserManagementRepository>();


// Add services to the container.
builder.Services.AddScoped<IOrder, OrderRepository>();
builder.Services.AddScoped<IStore, StoreService>();
builder.Services.AddScoped<IApiScheduleService, ApiScheduleService>();
builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

//// Improved CORS configuration
//var allowedOrigins = builder.Configuration.GetSection("AllowedOrigins").Get<string[]>()
//    ?? new[] { "http://100.42.177.77:90", "https://100.42.177.77:90" }; // Add both HTTP and HTTPS

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(
        policy =>
        {
            policy.AllowAnyOrigin()
                .AllowAnyHeader()
                .AllowAnyMethod();
        });
});

//builder.Services.AddCors(options =>
//{
//    options.AddDefaultPolicy(
//        policy =>
//        {
//            policy.AllowAnyOrigin()
//                .AllowAnyHeader()
//                .AllowAnyMethod();
//        });
//});
builder.Services.AddHttpContextAccessor();

builder.Services.AddAuthentication(
        options =>
        {
            options.DefaultScheme = IdentityConstants.ApplicationScheme;
            options.DefaultSignInScheme = IdentityConstants.ExternalScheme;
        })
    .AddIdentityCookies();
//builder.Services.AddControllers();
builder.Services.Configure<AppSettings>(builder.Configuration.GetSection("AppSettings"));
builder.Services.AddScoped<IUserService, UserRepository>();
builder.Services.AddScoped<IUserManagementService, UserManagementRepository>();
builder.Services.AddScoped<ICommonService, CommonRepository>();

var app = builder.Build();


// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseCors("ReactAppPolicy");

app.UseAuthentication();

app.UseCors();
app.UseCors("AllowAllOrigins");

app.UseAuthorization();

app.MapControllers();


app.Run();
