using AutoCare_AD02.Data;
using AutoCare_AD02.Repositories;
using AutoCare_AD02.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

// Registrar la conexion a SQL Server
builder.Services.AddSingleton<ConexionBD>();
// Registrar los repositorios
builder.Services.AddScoped<VehiculoRepository>();
builder.Services.AddScoped<TipoMantenimientoRepository>();
builder.Services.AddScoped<MantenimientoRepository>();
// Registrar los servicios de la capa de negocio
builder.Services.AddScoped<VehiculoService>();
builder.Services.AddScoped<TipoMantenimientoService>();
builder.Services.AddScoped<MantenimientoService>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();