using Microsoft.EntityFrameworkCore;
using ProjetWeb.Data;
using ProjetWeb.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer(); // IMPORTANT
builder.Services.AddSwaggerGen();           // IMPORTANT

var cs = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<AppDbContext>(opt => opt.UseSqlServer(cs));

builder.Services.AddScoped<IProductService, ProductService>();
builder.Services.AddScoped<ISupplierService, SupplierService>();
builder.Services.AddScoped<IRawMaterialService, RawMaterialService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();    // IMPORTANT
    app.UseSwaggerUI();  // IMPORTANT
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.MapControllers();

app.Run();
