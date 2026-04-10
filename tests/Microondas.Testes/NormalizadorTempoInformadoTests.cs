using Microondas.Aplicacao.Tempo;

namespace Microondas.Testes;

public class NormalizadorTempoInformadoTests
{
    [Theory]
    [InlineData(90, 90)]
    [InlineData(61, 61)]
    [InlineData(99, 99)]
    [InlineData(75, 75)]
    public void Entre_61_e_99_Converte_ComoMinutosSegundos(int entrada, int segundosEsperados)
    {
        var s = NormalizadorTempoInformado.ParaSegundosTotais(entrada);
        Assert.Equal(segundosEsperados, s);
    }

    [Theory]
    [InlineData(60, 60)]
    [InlineData(100, 100)]
    [InlineData(45, 45)]
    public void ForaDoIntervaloEspecial_MantemValor(int entrada, int esperado)
    {
        Assert.Equal(esperado, NormalizadorTempoInformado.ParaSegundosTotais(entrada));
    }

    [Fact]
    public void FormatarRelogio_90_Segundos_Eh_1_30()
    {
        Assert.Equal("1:30", NormalizadorTempoInformado.FormatarRelogio(90));
    }
}
