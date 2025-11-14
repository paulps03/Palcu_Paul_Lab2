using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Palcu_Paul_Lab2.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity;
var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorPages();

builder.Services.AddDbContext<Palcu_Paul_Lab2Context>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("Palcu_Paul_Lab2Context") ?? throw new InvalidOperationException("Connection string 'Palcu_Paul_Lab2Context' not found.")));

builder.Services.AddDbContext<Palcu_Paul_Lab2.Data.LibraryIdentityContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("Palcu_Paul_Lab2Context") ?? throw new InvalidOperationException("Connection string 'Palcu_Paul_Lab2Context' not found.")));

builder.Services.AddDefaultIdentity<IdentityUser>(options => options.SignIn.RequireConfirmedAccount = true)
    .AddEntityFrameworkStores<Palcu_Paul_Lab2.Data.LibraryIdentityContext>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapRazorPages();

app.Run();
