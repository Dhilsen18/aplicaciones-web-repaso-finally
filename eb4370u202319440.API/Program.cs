using eb4370u202319440.API.Logistics.Interfaces.REST.Swagger;
using eb4370u202319440.API.Logistics.Application.Internal.CommandServices;
using eb4370u202319440.API.Logistics.Application.Internal.QueryServices;
using eb4370u202319440.API.Logistics.Application.Services;
using eb4370u202319440.API.Logistics.Domain.Repositories;
using eb4370u202319440.API.Logistics.Infrastructure.Persistence.EFC.Repositories;
using eb4370u202319440.API.Operations.Application.Internal.ACL;
using eb4370u202319440.API.Operations.Interfaces.REST.Swagger;
using eb4370u202319440.API.Operations.Application.Internal.CommandServices;
using eb4370u202319440.API.Operations.Application.Services;
using eb4370u202319440.API.Operations.Domain.Repositories;
using eb4370u202319440.API.Operations.Infrastructure.Persistence.EFC.Repositories;
using eb4370u202319440.API.Shared.Domain.Repositories;
using eb4370u202319440.API.Shared.Infrastructure.Interfaces.ASP.Configuration;
using eb4370u202319440.API.Shared.Infrastructure.Persistence.EFC.Configuration;
using eb4370u202319440.API.Shared.Infrastructure.Persistence.EFC.Repositories;
using eb4370u202319440.API.Shared.Interfaces.REST;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRouting(options => options.LowercaseUrls = true);

builder.Services.AddControllers(options => options.Conventions.Add(new KebabCaseRouteNamingConvention()));

builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.EnableAnnotations();
    options.OperationFilter<RiderSwaggerExampleFilter>();
    options.OperationFilter<DeliverySwaggerExampleFilter>();
    options.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
    {
        Title = "URBANFOOD API",
        Version = "v1",
        Description = "RESTful API for URBANFOOD delivery platform operations."
    });
});

builder.Services.AddDbContext<AppDbContext>((serviceProvider, options) =>
{
    var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
    if (string.IsNullOrWhiteSpace(connectionString))
        throw new InvalidOperationException("Database connection string is not configured.");

    options.UseMySQL(connectionString)
        .UseLoggerFactory(serviceProvider.GetRequiredService<ILoggerFactory>())
        .EnableDetailedErrors();

    if (builder.Environment.IsDevelopment())
        options.EnableSensitiveDataLogging();
});

builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

builder.Services.AddScoped<IRiderRepository, RiderRepository>();
builder.Services.AddScoped<IRiderCommandService, RiderCommandService>();
builder.Services.AddScoped<IRiderQueryService, RiderQueryService>();

builder.Services.AddScoped<IDeliveryRepository, DeliveryRepository>();
builder.Services.AddScoped<ICustomerRepository, CustomerRepository>();
builder.Services.AddScoped<ILogisticsContextFacade, LogisticsContextFacade>();
builder.Services.AddScoped<IDeliveryCommandService, DeliveryCommandService>();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    context.Database.EnsureCreated();
}

app.UseExceptionHandler();

app.UseSwagger();
app.UseSwaggerUI(options =>
{
    options.SwaggerEndpoint("/swagger/v1/swagger.json", "URBANFOOD API v1");
});

app.UseHttpsRedirection();
app.MapControllers();

app.Run();
