using InventoryManagement.Data;

var builder = WebApplication.CreateBuilder(args);

// Register MVC and ADO.NET services.
builder.Services.AddControllersWithViews();
builder.Services.AddSingleton<DatabaseConnection>();
builder.Services.AddScoped<ProductRepository>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Product/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Product}/{action=Index}/{id?}");

app.Run();
