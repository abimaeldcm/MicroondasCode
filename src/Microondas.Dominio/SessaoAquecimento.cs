namespace Microondas.Dominio;

/// <summary>
/// Estado mutável de uma sessão de aquecimento em andamento ou pausada.
/// </summary>
public sealed class SessaoAquecimento
{
    public SessaoAquecimento(
        int segundosTotais,
        int potencia,
        char caractereProgresso,
        bool permiteAcrescentarTempo,
        OrigemPrograma origem)
    {
        if (segundosTotais < 1) throw new ArgumentOutOfRangeException(nameof(segundosTotais));
        if (potencia is < 1 or > 10) throw new ArgumentOutOfRangeException(nameof(potencia));

        SegundosTotaisIniciais = segundosTotais;
        SegundosRestantes = segundosTotais;
        Potencia = potencia;
        CaractereProgresso = caractereProgresso;
        PermiteAcrescentarTempo = permiteAcrescentarTempo;
        Origem = origem;
    }

    public int SegundosTotaisIniciais { get; }
    public int SegundosRestantes { get; set; }
    public int Potencia { get; }
    public char CaractereProgresso { get; }
    public bool PermiteAcrescentarTempo { get; }
    public OrigemPrograma Origem { get; }

    /// <summary>Texto acumulado durante o aquecimento (sem a frase final).</summary>
    public string TextoProgressoParcial { get; set; } = "";

    public void AcrescentarTrintaSegundos() => SegundosRestantes += 30;
}
