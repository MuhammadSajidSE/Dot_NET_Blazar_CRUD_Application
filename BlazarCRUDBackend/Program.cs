using BlazarCRUDBackend.Context;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var constr = builder.Configuration.GetConnectionString("Constring");
builder.Services.AddDbContext<BlazorDBContext>(options => options.UseSqlServer(constr));

// ? Correct CORS setup
builder.Services.AddCors(options =>
{
    options.AddPolicy("BlazorCRUD", policyBuilder =>
    {
        policyBuilder.WithOrigins("https://localhost:7294") // Blazor WASM origin
                     .AllowAnyHeader()
                     .AllowAnyMethod();
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseCors("BlazorCRUD"); // ? Must come BEFORE MapControllers

app.UseAuthorization();

app.MapControllers();

app.Run();
