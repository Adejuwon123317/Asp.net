
//step 1: 

var builder = WebApplication.CreateBuilder(args);

// step 2 : Add services to the container.
builder.Services.AddControllersWithViews();

//step 3:
var app = builder.Build();

// step 4: Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

// step 5:run the application
app.Run();
