namespace Microondas.Dominio;

/// <summary>
/// Estado da sessão de aquecimento (máquina de estados — Nível 1).
/// </summary>
public enum EstadoAquecimento
{
    Ocioso,
    EmExecucao,
    Pausado
}
