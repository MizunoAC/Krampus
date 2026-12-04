using Krampus.API.MiddleWare;
using Krampus.Application.Command;
using Krampus.cqrs;
using Krampus.Domain;
using Krampus.Domain.Repository;
using Krampus.Infrastructure.Cryptography;
using Krampus.Infrastructure.Persistence;
using Krampus.Infrastructure.Persistence.AppContext;
using Krampus.Infrastructure.Repository;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddCqrs(typeof(RegisterNewUserCommand).Assembly);
builder.Services.AddOpenApi();
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IPasswordHash, PasswordHash>();
builder.Services.AddScoped<IUnitOfWork>(sp => sp.GetRequiredService<AppDbContext>());
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<Middleware>();

var app = builder.Build();
app.UseExceptionHandler();
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();                          
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/openapi/v1.json", "v1");
    });
}



app.UseHttpsRedirection();
  
app.UseAuthorization();

app.MapControllers();

app.Run();
