using System.Text.Json.Serialization;
using AlisLoc.Domain.Services;
using AlisLoc.Infrastructure.Data;
using AlisLoc.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? "Data Source=alisloc.db";

builder.Services.AddDbContext<AlisLocDbContext>(options =>
    options.UseSqlite(connectionString));

builder.Services.AddScoped<CalculoLocacaoService>();
builder.Services.AddScoped<ContratoService>();
builder.Services.AddScoped<ContratoDocxService>();

builder.Services.AddControllers()
    .AddJsonOptions(opts =>
    {
        opts.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
    });

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "AlisLoc API",
        Version = "v1",
        Description = "Gestão de locações, parcelas, reajustes e contratos em .docx"
    });
    options.MapType<DateOnly>(() => new OpenApiSchema { Type = "string", Format = "date" });
});

var app = builder.Build();

app.UseDefaultFiles();
app.UseStaticFiles();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c => c.SwaggerEndpoint("/swagger/v1/swagger.json", "AlisLoc API v1"));
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();