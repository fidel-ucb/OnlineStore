using OnlineStore.Api.Configuration;
using OnlineStore.Api.Middleware;

Console.OutputEncoding = System.Text.Encoding.UTF8;
var builder = WebApplication.CreateBuilder(args);
builder.WebHost.UseUrls("http://localhost:5000");
builder.Services.AddStoreControllers();
builder.Services.AddStoreServices();
builder.Services.AddStoreCors();

var app = builder.Build();
app.UseCors();
app.UseMiddleware<ExceptionMiddleware>();
app.ConfigureObservers();
app.SeedData();
app.MapControllers();
app.Run();
