using AlisLoc.Domain.Entities;
using AlisLoc.Domain.Services;
using AlisLoc.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace AlisLoc.Infrastructure.Services;

public class ContratoService
{
    private readonly AlisLocDbContext _context;
    private readonly CalculoLocacaoService _calculoService;

    public ContratoService(AlisLocDbContext context, CalculoLocacaoService calculoService)
    {
        _context = context;
        _calculoService = calculoService;
    }

    public async Task<Contrato> CriarContratoComParcelasAsync(Contrato contrato, CancellationToken ct = default)
    {
        if (contrato.PrazoMeses <= 0)
            throw new ArgumentException("O prazo do contrato deve ser maior que zero.", nameof(contrato.PrazoMeses));

        if (contrato.ValorAluguel <= 0)
            throw new ArgumentException("O valor do aluguel deve ser maior que zero.", nameof(contrato.ValorAluguel));

        contrato.DataFim = contrato.DataInicio.AddMonths(contrato.PrazoMeses);
        contrato.Ativo = true;

        for (int i = 1; i <= contrato.PrazoMeses; i++)
        {
            var dataBase = contrato.DataInicio.AddMonths(i - 1);
            int ultimoDiaMes = DateTime.DaysInMonth(dataBase.Year, dataBase.Month);
            int diaVenc = Math.Clamp(contrato.DiaVencimento, 1, ultimoDiaMes);

            contrato.Parcelas.Add(new Parcela
            {
                NumeroParcela = i,
                DataVencimento = new DateOnly(dataBase.Year, dataBase.Month, diaVenc),
                ValorOriginal = contrato.ValorAluguel
            });
        }

        _context.Contratos.Add(contrato);
        await _context.SaveChangesAsync(ct);

        return contrato;
    }

    public async Task<Parcela?> RegistrarPagamentoParcelaAsync(
        int parcelaId,
        DateOnly dataPagamento,
        CancellationToken ct = default)
    {
        var parcela = await _context.Parcelas
            .Include(p => p.Contrato)
            .FirstOrDefaultAsync(p => p.Id == parcelaId, ct);

        if (parcela is null || parcela.Contrato is null)
            return null;

        var calculo = _calculoService.CalcularPagamento(
            parcela.ValorOriginal,
            parcela.DataVencimento,
            dataPagamento,
            parcela.Contrato.PercentualMultaAtraso,
            parcela.Contrato.PercentualJurosMensal);

        parcela.DataPagamento = dataPagamento;
        parcela.ValorMultaPago = calculo.ValorMulta;
        parcela.ValorJurosPago = calculo.ValorJuros;
        parcela.ValorTotalPago = calculo.ValorTotalAtualizado;

        await _context.SaveChangesAsync(ct);
        return parcela;
    }

    public async Task<int> AplicarReajusteEmParcelasPendentesAsync(
        int contratoId,
        decimal percentualIndiceAcumulado,
        CancellationToken ct = default)
    {
        var contrato = await _context.Contratos
            .Include(c => c.Parcelas)
            .FirstOrDefaultAsync(c => c.Id == contratoId, ct);

        if (contrato is null)
            return 0;

        var novoAluguel = _calculoService.CalcularReajusteAnual(contrato.ValorAluguel, percentualIndiceAcumulado);
        contrato.ValorAluguel = novoAluguel;

        int atualizadas = 0;
        foreach (var parcela in contrato.Parcelas.Where(p => !p.Paga))
        {
            parcela.ValorOriginal = _calculoService.CalcularReajusteAnual(parcela.ValorOriginal, percentualIndiceAcumulado);
            atualizadas++;
        }

        await _context.SaveChangesAsync(ct);
        return atualizadas;
    }

    public async Task<Contrato?> EncerrarContratoAsync(
        int contratoId,
        DateOnly? dataEncerramento = null,
        string? observacao = null,
        CancellationToken ct = default)
    {
        var contrato = await _context.Contratos
            .Include(c => c.Parcelas)
            .FirstOrDefaultAsync(c => c.Id == contratoId, ct);

        if (contrato is null)
            return null;

        contrato.Ativo = false;
        if (dataEncerramento.HasValue)
            contrato.DataFim = dataEncerramento.Value;

        if (!string.IsNullOrWhiteSpace(observacao))
        {
            contrato.ObservacoesVistoria = string.IsNullOrWhiteSpace(contrato.ObservacoesVistoria)
                ? $"[Encerramento] {observacao.Trim()}"
                : $"{contrato.ObservacoesVistoria} | [Encerramento] {observacao.Trim()}";
        }

        await _context.SaveChangesAsync(ct);
        return contrato;
    }
}