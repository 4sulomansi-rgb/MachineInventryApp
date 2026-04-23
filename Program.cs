using MedicineInventoryApp.Repositories;
using MedicineInventoryApp.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();
builder.Services.AddScoped<MedicineService>();
builder.Services.AddSingleton<IMedicineRepository, MedicineRepository>();

var app = builder.Build();

app.UseStaticFiles();
app.UseRouting();

app.MapControllers();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();