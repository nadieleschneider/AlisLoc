using AlisLoc.Domain.Services;
using Xunit;

namespace AlisLoc.Tests;

public class CalculoLocacaoServiceTests
{
    private readonly CalculoLocacaoService _service = new();

    [Fact]
    public void CalcularPagamento_SemAtraso_RetornaValorOriginalSemMultaOuJuros()
    {
        var vencimento = new DateOnly(2026, 11, 10);
        var pagamento = new DateOnly(2026, 11, 10);

        var resultado = _service.CalcularPagamento(880.00m, vencimento, pagamento);

        Assert.Equal(0, resultado.DiasAtraso);
        Assert.Equal(0m, resultado.ValorMulta);
        Assert.Equal(0m, resultado.ValorJuros);
        Assert.Equal(880.00m, resultado.ValorTotalAtualizado);
    }

    [Fact]
    public void CalcularPagamento_ComAtraso_CalculaMulta10PorCentoEJurosProRataDie()
    {
        var vencimento = new DateOnly(2026, 11, 10);
        var pagamento = new DateOnly(2026, 11, 20); // 10 dias de atraso

        var resultado = _service.CalcularPagamento(880.00m, vencimento, pagamento);

        // Multa 10% sobre R$ 880,00 = R$ 88,00
        // Juros 1% a.m. pro rata die (10/30 dias) sobre R$ 880,00 = R$ 2,93
        Assert.Equal(10, resultado.DiasAtraso);
        Assert.Equal(88.00m, resultado.ValorMulta);
        Assert.Equal(2.93m, resultado.ValorJuros);
        Assert.Equal(970.93m, resultado.ValorTotalAtualizado);
    }

    [Fact]
    public void CalcularReajusteAnual_IndicePositivo_AplicaPercentualCorretamente()
    {
        var reajustado = _service.CalcularReajusteAnual(880.00m, 5.0m);

        Assert.Equal(924.00m, reajustado);
    }
}