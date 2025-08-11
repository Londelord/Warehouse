using Microsoft.EntityFrameworkCore;
using Warehouse.Domain.Interfaces;
using Warehouse.Domain.Repositories;
using Warehouse.Infrastructure.DbContexts;
using Warehouse.Infrastructure.Initializers;
using Warehouse.Infrastructure.Repositories;

Console.OutputEncoding = System.Text.Encoding.UTF8;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<WarehouseDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DbConnectionString")));

builder.Services.AddMediatR(cfg =>
    cfg.RegisterServicesFromAssembly(typeof(Warehouse.Application.Common.AssemblyDesignation).Assembly));

builder.Services.AddAutoMapper(cfg =>
        cfg.AddMaps(typeof(Warehouse.Infrastructure.Common.AssemblyDesignation).Assembly),
    typeof(Warehouse.Application.Common.AssemblyDesignation));

builder.Services.AddScoped<IResourceRepository, ResourceRepository>();
builder.Services.AddScoped<IClientRepository, ClientRepository>();
builder.Services.AddScoped<IBalanceRepository, BalanceRepository>();
builder.Services.AddScoped<IUnitOfMeasureRepository, UnitOfMeasureRepository>();
builder.Services.AddScoped<IReceiptDocumentRepository, ReceiptDocumentRepository>();
builder.Services.AddScoped<IShipmentDocumentRepository, ShipmentDocumentRepository>();

builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors(cfg => cfg.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader());

app.MapControllers();

using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<WarehouseDbContext>();
    context.Database.EnsureCreated();
    await UnitsOfMeasureInitializer.Initialize(context);
    await ResourcesInitializer.Initialize(context);
    await BalancesInitializer.Initialize(context);
}

app.Run();