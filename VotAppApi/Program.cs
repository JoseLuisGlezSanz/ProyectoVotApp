using System.Text.Json.Serialization;
using VotAppApi.Models;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
//1
builder.Services.AddDbContext<VotAppDbContext>(opciones =>
    opciones.UseSqlServer(builder.Configuration.GetConnectionString("SqlServerConnection"))
);

//2
builder.Services.AddCors(opciones =>
    opciones.AddPolicy("VotAppPolicy", policy =>
        policy.WithOrigins("http://localhost:4200")
        .AllowAnyHeader()
        .AllowAnyMethod()
    )
);

//4
builder.Services.AddControllers().AddJsonOptions(
    x => x.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles
);

builder.Services.AddControllers(options =>
{
    options.SuppressImplicitRequiredAttributeForNonNullableReferenceTypes = true;
});

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
//3
app.UseCors("VotAppPolicy");

app.UseAuthorization();

app.MapControllers();

app.Run();

//dotnet ef dbcontext scaffold "name=SqlServerConnection" Microsoft.EntityFrameworkCore.SqlServer -o Models --no-pluralize --force