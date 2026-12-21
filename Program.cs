using Microsoft.EntityFrameworkCore;
using MVC_WebApp.Data;
using MVC_WebApp.Repository;
using MVC_WebApp.Repository.Interfaces;
using MVC_WebApp.Service;
using MVC_WebApp.Service.Interface;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

builder.Services.AddDbContext<ClinicDbContext>(options =>
{
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
});

builder.Services.AddScoped<IDoctor, DoctorRepo>();
builder.Services.AddScoped<IDoctorService, DoctorService>();
builder.Services.AddScoped<IAppoinment, AppointmentRepo>();
builder.Services.AddScoped<IAppoinmentService, AppoinmentService>();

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
    pattern: "{controller=Appointment}/{action=GetAppointment}/{id?}")
    .WithStaticAssets();


app.Run();
