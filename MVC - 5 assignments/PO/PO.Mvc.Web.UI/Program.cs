using Microsoft.EntityFrameworkCore;
using PO.Application;
using PO.Application.Contracts;
using PO.Application.Services;
using PO.Dal;
using PO.Entities;
using PO.Repository;

var builder = WebApplication.CreateBuilder(args);

//Register Services
builder.Services.AddDbContext<PoDbContext>(option =>
{
    option.UseSqlServer(builder.Configuration.GetConnectionString("PoDbConStr"));
});

//// Common Registry Registration
//builder.Services.AddScoped<CustomerService>();

builder.Services.AddServiceRegistrations();

//builder.Services.AddScoped<ICommonRepository<Customer>,CommonRepository<Customer>>();


builder.Services.AddRepositoryRegistration();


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
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
