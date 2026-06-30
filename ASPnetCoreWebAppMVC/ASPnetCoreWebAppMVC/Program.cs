var builder = WebApplication.CreateBuilder(args);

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
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

//app.MapDefaultControllerRoute(); // this is used to call the default (home/index) not for other, for other will will use 'MapControllerRoute'

//app.MapControllerRoute(
//    name: "default",  //------ this will be the default calling page when app will run.
//    pattern: "{controller=Home}/{action=Index}/{id?}");  //----- Convention Routing

app.MapControllers(); // this is required for Attribute Routing

app.Run();
