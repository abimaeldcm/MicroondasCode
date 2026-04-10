using Microondas.Dominio;

namespace Microondas.Aplicacao.Persistencia;

/// <summary>Armazena e recupera programas personalizados (JSON, SQL, etc.).</summary>
public interface IRepositorioProgramasAquecimento
{
    IReadOnlyList<ProgramaPersonalizado> ObterTodos();

    ProgramaPersonalizado? ObterPorId(string? id);

    void Salvar(IReadOnlyList<ProgramaPersonalizado> programas);
}
