using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Mvc;
using OnlineStore.Api.Abstractions;
using OnlineStore.Api.Data;
using OnlineStore.Api.Middleware;
using OnlineStore.Api.Notifications;
using OnlineStore.Api.Orders;
using OnlineStore.Api.Reports;

namespace OnlineStore.Api.Configuration;

/// <summary>Configura la API, los servicios compartidos y las operaciones de arranque.</summary>
public static class ServiceRegistration
{
    public static void AddStoreControllers(this IServiceCollection services)
    {
        services.AddControllers()
            .AddJsonOptions(options =>
            {
                var json = options.JsonSerializerOptions;
                json.UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow;
                json.RespectRequiredConstructorParameters = true;
                json.RespectNullableAnnotations = true;
                json.DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull;
            })
            .ConfigureApiBehaviorOptions(options =>
            {
                options.InvalidModelStateResponseFactory = _ =>
                    new BadRequestObjectResult(new { message = ExceptionMiddleware.InvalidRequest });
            });
    }

    public static void AddStoreServices(this IServiceCollection services)
    {
        services.AddSingleton<IInventory, InMemoryInventory>();
        services.AddSingleton<ISalesRegister, InMemorySalesRegister>();
        services.AddSingleton<OrderPublisher>();
        services.AddSingleton<OrderFacade>();
        services.AddSingleton<SalesReportService>();
        services.AddTransient<DataSeeder>();
    }

    public static void AddStoreCors(this IServiceCollection services) =>
        services.AddCors(options => options.AddDefaultPolicy(policy =>
            policy.WithOrigins("http://localhost:5173").WithMethods("GET", "POST").AllowAnyHeader()));

    public static void ConfigureObservers(this WebApplication app)
    {
        var publisher = app.Services.GetRequiredService<OrderPublisher>();
        publisher.Subscribe(new EmailNotificationCreator());
        publisher.Subscribe(new ConsoleNotificationCreator());
    }

    public static void SeedData(this WebApplication app) =>
        app.Services.GetRequiredService<DataSeeder>().Seed(app.Environment.ContentRootPath);
}
