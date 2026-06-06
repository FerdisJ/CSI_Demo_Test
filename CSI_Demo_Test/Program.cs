using CSI_Demo_Test.Application.Services;
using CSI_Demo_Test.Domain.Interfaces;
using CSI_Demo_Test.Infrastructure.Persistence;
using CSI_Demo_Test.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddDbContext<PraxisDbContext>(options =>
{
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection"));
});

//servicios para producto

builder.Services.AddScoped<IProductoRepository, ProductoRepository>();

builder.Services.AddScoped<ProductoService>();

//servicios para cliente

builder.Services.AddScoped<IClienteRepository, ClienteRepository>();

builder.Services.AddScoped<ClienteService>();

//servicios para pedido

builder.Services.AddScoped<IPedidoRepository, PedidoRepository>();
builder.Services.AddScoped<PedidoService>();

//movimientos de stock

builder.Services.AddScoped<IMovimientoStockRepository, MovimientoStockRepository>();

var app = builder.Build();

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();