using KHOTEL.Models;
using KHOTEL.Services;
using QuestPDF.Infrastructure;
using Microsoft.EntityFrameworkCore;



var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllersWithViews();

var connecttionString = builder.Configuration.GetConnectionString("KhotelContext");
builder.Services.AddDbContext<KhotelContext>(x => x.UseSqlServer(connecttionString));
QuestPDF.Settings.License = LicenseType.Community;
builder.Services.AddControllersWithViews();
builder.Services.AddTransient<MailService>();
builder.Services.AddSession();


var app = builder.Build();


if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseSession();
app.UseAuthorization();
app.MapStaticAssets();

app.MapControllerRoute(
    name: "Admin",
    pattern: "{area:exists}/{controller=TrangChuAdmin}/{action=TrangChuAdmin}/{id?}"
);

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=TrangChu}/{action=TrangChu}/{id?}")
    .WithStaticAssets();

app.Run();
