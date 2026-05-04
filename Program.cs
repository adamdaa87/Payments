using payments.Services;
using payments.Data;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddSingleton<IPaymentService, PaymentService>();

var app = builder.Build();

// Seed data
using (var scope = app.Services.CreateScope())
{
    DataSeeder.SeedPayments(scope.ServiceProvider);
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.MapControllers();

app.Run();
