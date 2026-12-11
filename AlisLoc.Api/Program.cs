using System.Text.Json.Serialization;
using AlisLoc.Domain.Entities;
using AlisLoc.Domain.Services;
using AlisLoc.Infrastructure.Data;
using AlisLoc.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

var azureDataDir = @"D:\home\site\wwwroot";
var defaultDbPath = Directory.Exists(azureDataDir)
    ? Path.Combine(azureDataDir, "alisloc.db")
    : "alisloc.db";

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? $"Data Source={defaultDbPath}";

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

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AlisLocDbContext>();
    var contratoService = scope.ServiceProvider.GetRequiredService<ContratoService>();
    db.Database.EnsureCreated();

    if (!await db.Contratos.AnyAsync())
    {
        var hoje = DateOnly.FromDateTime(DateTime.Today);

        var locadorDemo = new Locador
        {
            Nome = "Helena Martins",
            Cpf = "123.456.789-00",
            Rg = "4.123.456",
            Endereco = "Rua Bocaiúva, 1200, Centro, Florianópolis/SC",
            ChavePix = "financeiro@alislab.demo",
            TitularConta = "Helena Martins"
        };
        db.Set<Locador>().Add(locadorDemo);
        await db.SaveChangesAsync();

        async Task<Contrato> CriarDemoAsync(
            string locatarioNome, string cpf, string rg, string whats, string email,
            string apelido, string tipo, string endereco, string cidade, string uf,
            DateOnly inicio, int prazo, decimal valor, int diaVenc)
        {
            var locatario = new Locatario
            {
                Nome = locatarioNome,
                Cpf = cpf,
                Rg = rg,
                WhatsApp = whats,
                Email = email
            };
            var imovel = new Imovel
            {
                Apelido = apelido,
                Tipo = tipo,
                EnderecoCompleto = endereco,
                Cidade = cidade,
                Uf = uf,
                LocadorId = locadorDemo.Id
            };
            db.Set<Locatario>().Add(locatario);
            db.Set<Imovel>().Add(imovel);
            await db.SaveChangesAsync();

            return await contratoService.CriarContratoComParcelasAsync(new Contrato
            {
                ImovelId = imovel.Id,
                LocatarioId = locatario.Id,
                DataInicio = inicio,
                PrazoMeses = prazo,
                ValorAluguel = valor,
                DiaVencimento = diaVenc,
                IndiceReajuste = "IGP-M",
                ValorCaucao = valor,
                QuantidadeChaves = 2,
                ObservacoesVistoria = "Vistoria inicial registrada para demonstração."
            });
        }

        // Contrato 1: Ativo e em dia
        var c1 = await CriarDemoAsync(
            "Carlos Eduardo Mendes", "321.654.987-11", "5.987.654", "48999112233", "carlos.mendes@exemplo.com",
            "Apartamento 101 - Residencial Aurora", "APARTAMENTO", "Av. Getúlio Vargas, 450, Centro", "Florianópolis", "SC",
            hoje.AddMonths(-3), 12, 1650.00m, 10);

        foreach (var p in c1.Parcelas.OrderBy(x => x.NumeroParcela).Take(3))
            await contratoService.RegistrarPagamentoParcelaAsync(p.Id, p.DataVencimento);

        // Contrato 2: Ativo com parcela vencida (demonstra cálculo de multa e juros)
        var c2 = await CriarDemoAsync(
            "Mariana Costa Ferreira", "456.789.123-22", "6.543.210", "48998887766", "mariana.ferreira@exemplo.com",
            "Apartamento 202 - Edifício Horizonte", "APARTAMENTO", "Rua Felipe Schmidt, 890, Centro", "Florianópolis", "SC",
            hoje.AddMonths(-2), 12, 1400.00m, 5);

        var p1c2 = c2.Parcelas.OrderBy(x => x.NumeroParcela).First();
        await contratoService.RegistrarPagamentoParcelaAsync(p1c2.Id, p1c2.DataVencimento);

        // Contrato 3: Encerrado com histórico quitado
        var c3 = await CriarDemoAsync(
            "Rafael Almeida Souza", "789.123.456-33", "3.210.987", "48997776655", "rafael.souza@exemplo.com",
            "Casa 02 - Condomínio Jardim", "CASA", "Rua Lauro Linhares, 310, Trindade", "Florianópolis", "SC",
            hoje.AddMonths(-13), 12, 1250.00m, 15);

        foreach (var p in c3.Parcelas)
            await contratoService.RegistrarPagamentoParcelaAsync(p.Id, p.DataVencimento);

        await contratoService.EncerrarContratoAsync(c3.Id, hoje.AddDays(-10), "Entrega de chaves e vistoria final aprovada.");
    }
}

app.UseDefaultFiles();
app.UseStaticFiles();

app.UseSwagger();
app.UseSwaggerUI(c => c.SwaggerEndpoint("/swagger/v1/swagger.json", "AlisLoc API v1"));

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();