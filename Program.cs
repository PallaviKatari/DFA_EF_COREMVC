using DFA_EF_COREMVC.Filters;
using DFA_EF_COREMVC.Middleware;
using DFA_EF_COREMVC.Models;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services
builder.Services.AddControllersWithViews(options =>
{
    // Add global validation filter
    options.Filters.Add<ValidateModelAttribute>();
});

// Add DbContext (Database-First scaffolded context)
builder.Services.AddDbContext<MyDbContext>(options =>
{
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));

    // Log SQL to console (for development). Remove EnableSensitiveDataLogging in prod.
    options.LogTo(Console.WriteLine, Microsoft.Extensions.Logging.LogLevel.Information)
           .EnableSensitiveDataLogging();
});


//dotnet ef dbcontext scaffold "Server=(localdb)\MSSQLLocalDB;Database=DfaDemoDb;Trusted_Connection=True;" Microsoft.EntityFrameworkCore.SqlServer -o Models -c MyDbContext --force

var app = builder.Build();

// Use middleware
app.UseMiddleware<RequestLoggingMiddleware>();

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
