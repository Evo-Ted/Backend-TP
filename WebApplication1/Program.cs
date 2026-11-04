using DataAccess;
using DataAccess.Seed;
using Microsoft.EntityFrameworkCore;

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

builder.Services.AddScoped<Service.ICustomerService, Service.CustomerService>();
builder.Services.AddScoped<DataAccess.ICustomerDataAccess, DataAccess.EfCustomerDataAccess>();
builder.Services.AddScoped<Service.IAccountService, Service.AccountService>();
builder.Services.AddScoped<DataAccess.IAccountDataAccess, DataAccess.EfAccountDataAccess>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    await using var scope = app.Services.CreateAsyncScope();
    var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

    await context.Database.MigrateAsync();
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
