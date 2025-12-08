using Home_Fashion.Data;
using Home_Fashion.Repositories;
using Home_Fashion.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();


//builder.Services.AddDbContext<StoreContext>(options => options.UseSqlServer(
//    builder.Configuration.GetConnectionString("Connention")));
builder.Services.AddScoped<IcategoryRepository, categoryRepository>();
builder.Services.AddScoped<IproductRepository, productRepository>();
builder.Services.AddScoped<IorderRepository, orderRepository>();
builder.Services.AddScoped<IuserRepository, userRepository>();
builder.Services.AddScoped<IcategoryService, categoryService>();
builder.Services.AddScoped<IproductService, productService>();
builder.Services.AddScoped<IorderService, orderService>();
builder.Services.AddScoped<IuserService, userService>();


builder.Services.AddDbContext<StoreContext>(options =>
options.UseSqlServer("Server=DESKTOP-PKVNNGR;Database=ApiStore;Integrated Security=SSPI;Persist Security Info=False;TrustServerCertificate=True;"));

//options.UseSqlServer("Server=Srv2\\pupils;Database=apiStore;Integrated Security=SSPI;Persist Security Info=False;TrustServerCertificate=True;"));



var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
