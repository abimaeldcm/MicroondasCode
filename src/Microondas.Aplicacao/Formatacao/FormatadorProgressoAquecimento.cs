namespace Microondas.Aplicacao.Formatacao;

/// <summary>
/// Monta a string de progresso: a cada segundo, um grupo de N caracteres (N = potência), separados por espaço.
/// </summary>
public static class FormatadorProgressoAquecimento
{
    public const string FraseConclusao = "Aquecimento concluído";

    /// <summary>Acrescenta o grupo referente a um segundo de aquecimento.</summary>
    public static string AcrescentarGrupoPorSegundo(string textoAtual, int potencia, char caractere)
    {
        if (potencia < 1) potencia = 1;
        var grupo = new string(caractere, potencia);
        return string.IsNullOrEmpty(textoAtual) ? grupo : textoAtual + " " + grupo;
    }

    public static string ComFraseFinal(string textoAteUltimoSegundo) =>
        string.IsNullOrEmpty(textoAteUltimoSegundo)
            ? FraseConclusao
            : textoAteUltimoSegundo + " " + FraseConclusao;
}
