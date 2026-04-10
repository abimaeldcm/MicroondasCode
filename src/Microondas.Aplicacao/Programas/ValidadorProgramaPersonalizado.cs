using Microondas.Dominio;

namespace Microondas.Aplicacao.Programas;

public static class ValidadorProgramaPersonalizado
{
    public const int SegundoMinimo = 1;
    public const int SegundoMaximo = 86400; // 24 h — limite prático para programa guardado

    /// <summary>Valida candidato a novo programa (Id pode ser <see cref="Guid.Empty"/> antes de gerar).</summary>
    public static string? Validar(
        ProgramaPersonalizado candidato,
        IRegistroCaracteresAquecimento registroCaracteres)
    {
        if (string.IsNullOrWhiteSpace(candidato.Nome))
            return "Nome é obrigatório.";

        if (string.IsNullOrWhiteSpace(candidato.Alimento))
            return "Alimento é obrigatório.";

        if (candidato.Potencia is < 1 or > 10)
            return "Potência deve estar entre 1 e 10.";

        if (candidato.DuracaoTotalSegundos < SegundoMinimo
            || candidato.DuracaoTotalSegundos > SegundoMaximo)
            return $"Tempo deve ser entre {SegundoMinimo} e {SegundoMaximo} segundos.";

        if (candidato.CaractereAquecimento == '.')
            return "O caractere de aquecimento não pode ser o ponto ('.') reservado ao modo manual.";

        if (!registroCaracteres.CaractereEstaDisponivel(candidato.CaractereAquecimento, candidato.Id))
            return "Esse caractere já está em uso em outro programa (pré-definido ou personalizado).";

        return null;
    }
}
