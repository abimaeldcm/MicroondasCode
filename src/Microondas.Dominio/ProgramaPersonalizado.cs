namespace Microondas.Dominio;

/// <summary>
/// Programa cadastrado pelo usuário (Nível 3), persistido em arquivo ou banco.
/// </summary>
public sealed record ProgramaPersonalizado(
    Guid Id,
    string Nome,
    string Alimento,
    int DuracaoTotalSegundos,
    int Potencia,
    char CaractereAquecimento,
    string? Instrucoes
);
