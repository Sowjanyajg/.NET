using FoodOrdering.API.Data;
using FoodOrdering.API.Middleware;
using FoodOrdering.API.Repositories;
using FoodOrdering.API.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Controllers & Swagger
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Database
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")));

// Dependency Injection
builder.Services.AddScoped<ICategoryRepository,  CategoryRepository>();
builder.Services.AddScoped<ICategoryService,     CategoryService>();
builder.Services.AddScoped<IFoodItemRepository,  FoodItemRepository>();
builder.Services.AddScoped<IFoodItemService,     FoodItemService>();
builder.Services.AddScoped<ICustomerRepository,  CustomerRepository>();
builder.Services.AddScoped<ICustomerService,     CustomerService>();
builder.Services.AddScoped<IOrderRepository,     OrderRepository>();
builder.Services.AddScoped<IOrderService,        OrderService>();

var app = builder.Build();

// Middleware
app.UseMiddleware<ExceptionMiddleware>();
app.UseMiddleware<RequestLoggingMiddleware>();
app.UseSwagger();
app.UseSwaggerUI();
app.UseHttpsRedirection();
app.MapControllers();

app.Run();