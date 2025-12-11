using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using WEBAPI.Data;
using WEBAPI.Services.Carro;
using WEBAPI.Services.Marca;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();

// 1. Adiciona o serviço Swagger/OpenAPI
builder.Services.AddEndpointsApiExplorer(); // Necessário para que o SwaggerGen descubra os endpoints
builder.Services.AddSwaggerGen();           // Usa o Swashbuckle

// DI da service
builder.Services.AddScoped<IMarcaInterface, MarcaService>();
builder.Services.AddScoped<ICarroInterface, CarroService>();

// DbContext
builder.Services.AddDbContext<AppDbContext>(options =>
{
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
});

var app = builder.Build();

// 2. Habilita o middleware do Swagger
if (app.Environment.IsDevelopment()) // Opcional: Ativar apenas em desenvolvimento
{
    app.UseSwagger();

    app.UseSwaggerUI(options =>
    {
        // O endpoint padrão do Swashbuckle é /swagger/v1/swagger.json
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "WEBAPI v1");
    });
}
app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
