// using... (mantén las importaciones existentes)
using Microsoft.EntityFrameworkCore;
using CRM_API.Data;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

// Configuración de la conexión a SQLite
builder.Services.AddDbContext<CRMDBContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

// Aplicar migraciones al inicio (opcional, para desarrollo)
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<CRMDBContext>();
    dbContext.Database.Migrate();
}

app.Run();