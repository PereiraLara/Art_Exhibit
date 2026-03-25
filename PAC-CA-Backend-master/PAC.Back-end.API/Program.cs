using Microsoft.EntityFrameworkCore;
using PAC.Back_end.Application.Interfaces.Repositories;
using PAC.Back_end.Application.Interfaces.Services;
using PAC.Back_end.Application.Services;
//using PAC.Back_end.Infrastructure.Background;
using PAC.Back_end.Infrastructure.Data;
using PAC.Back_end.Infrastructure.Repositories;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

// Register the database context
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

// ===  ADD TO HERE ===
// Register services and repositories
builder.Services.AddScoped<IProductRepository, ProductRepository>();
builder.Services.AddScoped<IProductService, ProductService>();

builder.Services.AddScoped<IOeuvreRepository, OeuvreRepository>();
builder.Services.AddScoped<IOeuvreService, OeuvreService>();

builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IUserService, UserService>();

builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<ITokenService, TokenService>();

builder.Services.AddScoped<IEvaluationRepository, EvaluationRepository>();
builder.Services.AddScoped<IEvaluationService, EvaluationService>();

builder.Services.AddScoped<IVenteRepository, VenteRepository>();
builder.Services.AddScoped<IVenteService, VenteService>();

builder.Services.AddScoped<IEnchereRepository, EnchereRepository>();
builder.Services.AddScoped<IEnchereService, EnchereService>();

//builder.Services.AddHostedService<EnchereBackgroundService>();

//builder.Services.AddCors(options =>
//{
//    options.AddPolicy("AllowBlazor",
//        policy =>
//        {
//            policy
//                .WithOrigins("https://localhost:7045") // Blazor WASM URL
//                .AllowAnyHeader()
//                .AllowAnyMethod();
//        });
//});

builder.Services.AddCors(options =>
{
    options.AddPolicy("frontend", policy =>
    {
        policy.WithOrigins("https://localhost:7045")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

// Build the app before calling any 'app.*' methods to avoid CS0841.
var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
    //app.UseSwaggerUI(options =>
    //{
    //    options.SwaggerEndpoint("/openapi/v1.json", "v1");
    //});
}

app.UseHttpsRedirection();
app.UseStaticFiles();

// Apply the CORS policy registered on the builder.
// Ensure the policy name matches ("frontend").
app.UseCors("frontend");

app.UseAuthorization();

app.MapControllers();

app.Run();
