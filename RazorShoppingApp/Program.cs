using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.EntityFrameworkCore;
using RazorShoppingApp.Data;
using RazorShoppingApp.Data.Repositories;
using RazorShoppingApp.Services;

var builder = WebApplication.CreateBuilder(args);
builder.AddApplication();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseMigrationsEndPoint();

    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

    await db.Database.MigrateAsync();

    await IdentitySeeder.SeedAsync(scope.ServiceProvider);
    await ProductSeeder.SeedAsync(
        db,
        scope.ServiceProvider.GetRequiredService<IHttpClientFactory>().CreateClient("Api"));
    await CustomerSeeder.SeedAsync(scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>());
    await OrderSeeder.SeedAsync(db);
}
else
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

if (!(app.Environment.IsDevelopment() && app.Configuration.GetValue<bool>("DisableHttpsRedirection")))
{
    app.UseHttpsRedirection();
}

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();
app.MapRazorPages()
   .WithStaticAssets();

app.Run();



static class DependencyInjection
{
    public static WebApplicationBuilder AddApplication(this WebApplicationBuilder builder)
    {
        var services = builder.Services;
        var config = builder.Configuration;

        var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? throw new Exception("Default Connection String is missing.");

        builder.Services.AddDbContext<AppDbContext>(options => options.UseSqlServer(connectionString));

        builder.Services.AddHttpClient("Api", x =>
        {
            x.BaseAddress = new("https://dummyjson.com/");
        });

        builder.Services
            .AddIdentity<ApplicationUser, IdentityRole>()
            .AddEntityFrameworkStores<AppDbContext>()
            .AddDefaultTokenProviders()
            .AddDefaultUI();

        builder.Services.AddAuthorizationBuilder()
            .AddPolicy(Roles.Customer, policy => policy.RequireRole(Roles.Customer, Roles.Admin))
            .AddPolicy(Roles.Admin, policy => policy.RequireRole(Roles.Admin));

        builder.Services.ConfigureApplicationCookie(options =>
        {
            options.LoginPath = "/Identity/Account/Login";
            options.AccessDeniedPath = "/Identity/Account/AccessDenied";
        });

        builder.Services.AddTransient<IEmailSender, EmailSender>();
        builder.Services.AddScoped<BasketService>();
        builder.Services.AddScoped<OrderService>();
        builder.Services.AddScoped<ICurrentUser, CurrentUser>();
        builder.Services.AddScoped<UserManagementService>();
        builder.Services.AddScoped<ProductRepository>();
        builder.Services.AddScoped<BasketRepository>();
        builder.Services.AddScoped<OrderRepository>();


        builder.Services.AddMemoryCache();
        builder.Services.AddDatabaseDeveloperPageExceptionFilter();

        builder.Services.AddHostedService<BasketCleanerService>();

        builder.Services.AddRazorPages(options =>
        {
            options.Conventions.AuthorizeFolder("/Dashboard", Roles.Admin);
            options.Conventions.AuthorizePage("/Basket");
            options.Conventions.AuthorizePage("/Orders");
            options.Conventions.AuthorizePage("/Order");
        });


        return builder;
    }
}