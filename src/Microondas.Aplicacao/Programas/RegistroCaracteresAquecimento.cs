using Microondas.Aplicacao.Persistencia;

namespace Microondas.Aplicacao.Programas;

public sealed class RegistroCaracteresAquecimento : IRegistroCaracteresAquecimento
{
    private readonly IRepositorioProgramasAquecimento _repositorio;

    public RegistroCaracteresAquecimento(IRepositorioProgramasAquecimento repositorio) =>
        _repositorio = repositorio;

    public bool CaractereEstaDisponivel(char caractere, Guid? ignorarIdPersonalizado = null)
    {
        if (CatalogoProgramasPreDefinidos.Todos.Any(p => p.CaractereAquecimento == caractere))
            return false;

        foreach (var p in _repositorio.ObterTodos())
        {
            if (ignorarIdPersonalizado.HasValue && p.Id == ignorarIdPersonalizado.Value)
                continue;
            if (p.CaractereAquecimento == caractere)
                return false;
        }

        return true;
    }
}
