var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews(); // MVC + Views
// If you want only API later, you can switch to AddControllers() instead.

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

// Traditional MVC route (still works for existing views)
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

// Explicit API controllers mapping (not strictly required when using MapControllerRoute, but clearer)
app.MapControllers();

// Convenience root endpoint for quick API discovery
app.MapGet("/", () => Results.Redirect("/api/cities"));

app.Run();