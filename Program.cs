using Microsoft.EntityFrameworkCore;
using rental_manager.api;
using rental_manager.database;
using rental_manager.dto;
using rental_manager.interfaces;
using rental_manager.services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new()
    {
        Title = "Rental Manager API",
        Version = "v1",
        Description = "Демонстрационный backend аренды оборудования: арендаторы, техника, аренды, платежи, обслуживание, акт аренды."
    });
});

var connectionString = builder.Configuration.GetConnectionString("Postgres")
    ?? throw new InvalidOperationException("Не найдена строка подключения ConnectionStrings:Postgres.");

builder.Services.AddDbContext<RentalDbContext>(options =>
{
    options.UseNpgsql(connectionString);
});

builder.Services.AddScoped<ICustomerService, CustomerService>();
builder.Services.AddScoped<IEquipmentService, EquipmentService>();
builder.Services.AddScoped<IRentalService, RentalService>();
builder.Services.AddScoped<IPaymentService, PaymentService>();
builder.Services.AddScoped<IMaintenanceService, MaintenanceService>();
builder.Services.AddScoped<IActService, ActService>();
builder.Services.AddScoped<IMapper, Mapper>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    using (var scope = app.Services.CreateScope())
    {
        var db = scope.ServiceProvider.GetRequiredService<RentalDbContext>();
        await db.Database.EnsureCreatedAsync();
        await SeedData.InitializeAsync(db);
    }

    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "Rental Manager API v1");
        options.RoutePrefix = "swagger";
    });
}

var api = app.MapGroup("/api");
api.MapCustomersEndpoints();
api.MapEquipmentEndpoints();
api.MapRentalsEndpoints();
api.MapPaymentsEndpoints();

app.MapGet("/", () => Results.Ok(new
{
    message = "Rental Manager API работает. Откройте /api/customers, /api/equipment, /api/rentals, /api/payments или /swagger."
}));

await app.RunAsync();
