namespace Microondas.Dominio;

/// <summary>
/// Programa de aquecimento fixo do fabricante (Nível 2). Imutável.
/// </summary>
public sealed record ProgramaPreDefinido(
    string Id,
    string Nome,
    string Alimento,
    int DuracaoTotalSegundos,
    int Potencia,
    char CaractereAquecimento,
    string Instrucoes
);
