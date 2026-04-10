using Microondas.Aplicacao.Formatacao;

namespace Microondas.Testes;

public class FormatadorProgressoAquecimentoTests
{
    [Fact]
    public void Cada_Segundo_Acrescenta_Grupo_De_Potencia_Caracteres()
    {
        var p = "";
        p = FormatadorProgressoAquecimento.AcrescentarGrupoPorSegundo(p, 1, '.');
        Assert.Equal(".", p);
        p = FormatadorProgressoAquecimento.AcrescentarGrupoPorSegundo(p, 1, '.');
        Assert.Equal(". .", p);
        p = FormatadorProgressoAquecimento.AcrescentarGrupoPorSegundo(p, 3, '.');
        Assert.Equal(". . ...", p);
    }

    [Fact]
    public void Frase_Final_Concatena()
    {
        var t = FormatadorProgressoAquecimento.ComFraseFinal(". .");
        Assert.EndsWith(FormatadorProgressoAquecimento.FraseConclusao, t);
        Assert.Contains(". .", t);
    }
}
