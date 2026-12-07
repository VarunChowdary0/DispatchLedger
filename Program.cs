var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
Console.WriteLine("Printing Conn String from appSettings.json: "+builder.Configuration.GetConnectionString("DefaultConnection"));
Console.WriteLine("App name: "+builder.Configuration["AppSettings:ApplicationName"]);
Console.WriteLine("Max login attempts: "+builder.Configuration.GetValue<int>("AppSettings:MaxLogInAttempts"));

var app = builder.Build();
var logger = app.Services.GetRequiredService<ILogger<Program>>();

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

app.MapGet("/api/{name}/role/{roleName}",
    (string name, string roleName) => $"The role of {name} is {roleName}");

logger.LogInformation("Application is running (information)");
logger.LogWarning("Something is wrong (information)");
logger.LogError("An Error occured (Error)");
app.Run();
