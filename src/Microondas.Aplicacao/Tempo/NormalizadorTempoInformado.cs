namespace Microondas.Aplicacao.Tempo;

/// <summary>
/// Regra do enunciado: valor entre 61 e 99 é tratado como mmss (ex.: 90 → 1 min 30 s = 90 s totais).
/// </summary>
public static class NormalizadorTempoInformado
{
    public const int SegundoMinimo = 1;
    public const int SegundoMaximo = 2 * 60;

    /// <summary>
    /// Converte o número informado pelo usuário em segundos totais após a regra especial 61–99.
    /// </summary>
    /// <summary>Enunciado: maior que 60 e menor que 100 (tipicamente 61–99).</summary>
    public static int ParaSegundosTotais(int valorBruto)
    {
        if (valorBruto is > 60 and < 100)
            return (valorBruto / 60) * 60 + (valorBruto % 60);

        return valorBruto;
    }

    public static bool EstaNoIntervaloPermitidoAposNormalizacao(int segundos) =>
        segundos is >= SegundoMinimo and <= SegundoMaximo;

    /// <summary>Formata como m:ss para exibição (ex.: 90 → "1:30").</summary>
    public static string FormatarRelogio(int segundosTotais)
    {
        if (segundosTotais < 0) segundosTotais = 0;
        var m = segundosTotais / 60;
        var s = segundosTotais % 60;
        return $"{m}:{s:D2}";
    }
}
