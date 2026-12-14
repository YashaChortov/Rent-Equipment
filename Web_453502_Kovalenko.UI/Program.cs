using Microsoft.EntityFrameworkCore;
using RentEquipment.UI.Data;
using RentEquipment.UI.Extensions;
using RentEquipment.UI.Models;

var builder = WebApplication.CreateBuilder(args);

// В этом методе будем регистрировать созданные сервисы
builder.RegisterCustomServices();

builder.Services.AddRazorPages();

// Add services to the container.
builder.Services.AddControllersWithViews();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

// Чтобы Razor Pages внутри области работали, подключаем Razor Pages
app.MapRazorPages();

app.Run();
