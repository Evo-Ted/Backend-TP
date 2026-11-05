using DataAccess;
using DataAccess.Seed;
using Microsoft.EntityFrameworkCore;
using Bank.MiddleWare;
using Service.Account;
using Service.Customer;
using DataAccess.Account;
using DataAccess.Customer;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddDbContext<DataAccess.AppDbContext>(options =>
{
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection"));
    if (builder.Environment.IsDevelopment())
    {
        options.UseSeeding(DemoData.Seed);
        options.UseAsyncSeeding(DemoData.SeedAsync);
    }
});

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddScoped<ICustomerService, CustomerService>();
builder.Services.AddScoped<ICustomerDataAccess, EfCustomerDataAccess>();
builder.Services.AddScoped<IAccountService, AccountService>();
builder.Services.AddScoped<IAccountDataAccess, EfAccountDataAccess>();

var app = builder.Build();

// Apply migrations and seed the database in development environment
if (app.Environment.IsDevelopment())
{
    await using var scope = app.Services.CreateAsyncScope();
    var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

    await context.Database.MigrateAsync();
}

// Middleware for logging requests and responses
app.UseMiddleware<ExceptionHandlingMiddleware>();
app.UseMiddleware<RequestLoggingMiddleware>();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
