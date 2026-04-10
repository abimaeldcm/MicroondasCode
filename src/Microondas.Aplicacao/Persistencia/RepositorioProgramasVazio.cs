using Microondas.Dominio;

namespace Microondas.Aplicacao.Persistencia;

/// <summary>Repositório sem dados — útil em testes do serviço de aquecimento.</summary>
public sealed class RepositorioProgramasVazio : IRepositorioProgramasAquecimento
{
    public IReadOnlyList<ProgramaPersonalizado> ObterTodos() => [];

    public ProgramaPersonalizado? ObterPorId(string? id) => null;

    public void Salvar(IReadOnlyList<ProgramaPersonalizado> programas)
    {
    }
}
