using KhungHinh.Data;
using KhungHinh.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

var grantAdmin = args.Length == 2 && args[0] == "--grant-admin";
var builder = WebApplication.CreateBuilder(grantAdmin ? [] : args);
var connection = builder.Configuration.GetConnectionString("DefaultConnection");
if (string.IsNullOrWhiteSpace(connection))
    throw new InvalidOperationException("Cần cấu hình ConnectionStrings:DefaultConnection cho SQL Server.");

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connection, server => server.EnableRetryOnFailure()));
builder.Services.AddDefaultIdentity<IdentityUser>(options =>
    options.SignIn.RequireConfirmedAccount = builder.Environment.IsDevelopment())
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<ApplicationDbContext>();
builder.Services.AddControllersWithViews(options => options.Filters.Add(new AutoValidateAntiforgeryTokenAttribute()));
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.Cookie.Name = ".KhungHinh.Cart";
    options.Cookie.IsEssential = true;
    options.IdleTimeout = TimeSpan.FromHours(2);
});
builder.Services.AddScoped<CartSession>();
builder.Services.AddSingleton<PosterStorage>();
builder.Services.AddScoped<OrderMailer>();

var app = builder.Build();

if (app.Environment.IsDevelopment() || grantAdmin)
{
    await using var scope = app.Services.CreateAsyncScope();
    await scope.ServiceProvider.GetRequiredService<ApplicationDbContext>().Database.MigrateAsync();
    if (grantAdmin)
    {
        Environment.ExitCode = await AdminAccess.GrantAsync(scope.ServiceProvider, args[1]);
        return;
    }
}
else
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
    app.UseHttpsRedirection();
}

app.UseRouting();
app.UseSession();
app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();
app.MapControllerRoute("default", "{controller=Movies}/{action=Index}/{id?}").WithStaticAssets();
app.MapRazorPages().WithStaticAssets();
app.Run();
