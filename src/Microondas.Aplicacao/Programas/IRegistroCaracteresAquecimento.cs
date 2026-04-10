namespace Microondas.Aplicacao.Programas;

/// <summary>Consulta de caracteres já usados (pré-definidos + personalizados persistidos).</summary>
public interface IRegistroCaracteresAquecimento
{
    /// <param name="ignorarIdPersonalizado">Ao editar um programa, ignora o próprio registro (não usado no cadastro atual).</param>
    bool CaractereEstaDisponivel(char caractere, Guid? ignorarIdPersonalizado = null);
}
