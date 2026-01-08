using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using sala_de_sport.Data;
var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorPages();
builder.Services.AddDbContext<sala_de_sportContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("sala_de_sportContext") ?? throw new InvalidOperationException("Connection string 'sala_de_sportContext' not found.")));

builder.Services.AddDefaultIdentity<IdentityUser>(options =>
{
    options.SignIn.RequireConfirmedAccount = false;
    options.Password.RequireDigit = false;
    options.Password.RequireLowercase = false;
    options.Password.RequireUppercase = false;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequiredLength = 4;
    })
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<sala_de_sportContext>();

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("adminPolicy",
         policy => policy.RequireRole("Admin"));
});

builder.Services.AddRazorPages(options =>
{
    options.Conventions.AuthorizeFolder("/Members", "AdminPolicy");
    options.Conventions.AllowAnonymousToPage("/Trainers/Index");
    options.Conventions.AllowAnonymousToPage("/Trainers/Details");
    options.Conventions.AuthorizeFolder("/Studios", "AdminPolicy");
    options.Conventions.AllowAnonymousToPage("/Studios/Index");
    options.Conventions.AllowAnonymousToPage("/Studios/Details");
    options.Conventions.AuthorizePage("/GymClasses/Create", "AdminPolicy");
    options.Conventions.AuthorizePage("/GymClasses/Edit", "AdminPolicy");
    options.Conventions.AuthorizePage("/GymClasses/Delete", "AdminPolicy");
});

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

app.UseAuthentication();

app.UseAuthorization();

app.MapRazorPages();

app.MapGet("/", context => {
    context.Response.Redirect("/GymClasses/Index");
    return Task.CompletedTask;
});

app.Run();
