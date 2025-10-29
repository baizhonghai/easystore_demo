using ECommerce.Data;
using ECommerce.Services;
using ECommerce.Filters;
using Serilog; // 1. 引入 Serilog
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// 2. 配置 Serilog
builder.Host.UseSerilog((context, configuration) => 
    configuration.ReadFrom.Configuration(context.Configuration));

// 注册服务
builder.Services.AddControllers();
builder.Services.AddOpenApi();

// 注册自定义 Filter
builder.Services.AddScoped<LogActionParametersAttribute>();

// ✅ 添加 CORS 服务
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()      // 允许任意来源（生产环境建议改成具体域名）
              .AllowAnyMethod()      // 允许任意 HTTP 方法
              .AllowAnyHeader();     // 允许任意 Header
    });
});

// DbContext
builder.Services.AddDbContext<ECommerceDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// UserService
builder.Services.AddScoped<UserService>();
builder.Services.AddScoped<CategoryService>();
builder.Services.AddScoped<BannerService>();
builder.Services.AddScoped<ProductService>();
builder.Services.AddScoped<HomeService>();
builder.Services.AddScoped<CartService>();
builder.Services.AddScoped<OrderService>();
builder.Services.AddScoped<IPaymentService, MockPaymentService>(); // 注册支付服务
builder.Services.AddHttpContextAccessor(); // 注册 HttpContextAccessor


// JWT 身份验证
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = "JwtBearer";
    options.DefaultChallengeScheme = "JwtBearer";
})
.AddJwtBearer("JwtBearer", options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = builder.Configuration["Jwt:Issuer"],
        ValidAudience = builder.Configuration["Jwt:Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]))
    };
});

var app = builder.Build();

// 3. 使用 Serilog 请求日志记录 (可选但推荐)
app.UseSerilogRequestLogging();

// Swagger/OpenAPI
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

// 中间件
app.UseHttpsRedirection();

// 1. 启用静态文件服务，让服务器可以访问 wwwroot 中的文件
// UseDefaultFiles 必须在 UseStaticFiles 之前，以便为根 URL 提供 index.html
app.UseDefaultFiles();
app.UseStaticFiles();

// 2. 添加路由中间件
app.UseRouting();

// 3. 启用 CORS
app.UseCors("AllowAll");

// 4. 认证与授权
app.UseAuthentication();
app.UseAuthorization();

// 5. 映射端点
app.MapControllers();

// 配置 SPA 回退路由，所有未匹配的路由都指向 index.html
app.MapFallbackToFile("index.html");

app.Run();
