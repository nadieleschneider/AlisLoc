namespace AlisLoc.Domain.Services;

public record ResultadoCalculoAtraso(
    decimal ValorOriginal,
    int DiasAtraso,
    decimal ValorMulta,
    decimal ValorJuros,
    decimal ValorTotalAtualizado
);

public class CalculoLocacaoService
{
    public ResultadoCalculoAtraso CalcularPagamento(
        decimal valorAluguel,
        DateOnly dataVencimento,
        DateOnly dataPagamento,
        decimal percentualMulta = 10.0m,
        decimal percentualJurosMensal = 1.0m)
    {
        if (dataPagamento <= dataVencimento)
        {
            return new ResultadoCalculoAtraso(
                ValorOriginal: valorAluguel,
                DiasAtraso: 0,
                ValorMulta: 0m,
                ValorJuros: 0m,
                ValorTotalAtualizado: valorAluguel
            );
        }

        int diasAtraso = dataPagamento.DayNumber - dataVencimento.DayNumber;

        // Multa moratória fixa de 10%
        decimal valorMulta = Math.Round(valorAluguel * (percentualMulta / 100m), 2);

        // Juros de 1% ao mês pro rata die (base comercial de 30 dias)
        decimal taxaDiaria = (percentualJurosMensal / 100m) / 30m;
        decimal valorJuros = Math.Round(valorAluguel * taxaDiaria * diasAtraso, 2);

        decimal total = valorAluguel + valorMulta + valorJuros;

        return new ResultadoCalculoAtraso(
            ValorOriginal: valorAluguel,
            DiasAtraso: diasAtraso,
            ValorMulta: valorMulta,
            ValorJuros: valorJuros,
            ValorTotalAtualizado: total
        );
    }

    public decimal CalcularReajusteAnual(decimal valorAtual, decimal percentualIndiceAcumulado)
    {
        // Só aplica reajuste se a variação acumulada do índice for positiva
        if (percentualIndiceAcumulado <= 0m)
            return valorAtual;

        return Math.Round(valorAtual * (1 + (percentualIndiceAcumulado / 100m)), 2);
    }
}