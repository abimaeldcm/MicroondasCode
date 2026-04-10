using Microondas.Dominio;

namespace Microondas.Aplicacao.Programas;

/// <summary>
/// Os cinco programas obrigatórios do enunciado — não editáveis em tempo de execução.
/// </summary>
public static class CatalogoProgramasPreDefinidos
{
    private static readonly ProgramaPreDefinido[] Itens =
    [
        new(
            Id: "pipoca",
            Nome: "Pipoca",
            Alimento: "Pipoca (de micro-ondas)",
            DuracaoTotalSegundos: 3 * 60,
            Potencia: 7,
            CaractereAquecimento: '*',
            Instrucoes:
                "Observar o barulho de estouros do milho; caso houver um intervalo de mais de 10 segundos entre um estouro e outro, interrompa o aquecimento."),

        new(
            Id: "leite",
            Nome: "Leite",
            Alimento: "Leite",
            DuracaoTotalSegundos: 5 * 60,
            Potencia: 5,
            CaractereAquecimento: '#',
            Instrucoes:
                "Cuidado com aquecimento de líquidos: o choque térmico aliado ao movimento do recipiente pode causar fervura imediata, com risco de queimaduras."),

        new(
            Id: "carnes-boi",
            Nome: "Carnes de boi",
            Alimento: "Carne em pedaço ou fatias",
            DuracaoTotalSegundos: 14 * 60,
            Potencia: 4,
            CaractereAquecimento: '=',
            Instrucoes:
                "Interrompa o processo na metade e vire o conteúdo com a parte de baixo para cima para descongelamento uniforme."),

        new(
            Id: "frango",
            Nome: "Frango",
            Alimento: "Frango (qualquer corte)",
            DuracaoTotalSegundos: 8 * 60,
            Potencia: 7,
            CaractereAquecimento: '+',
            Instrucoes:
                "Interrompa o processo na metade e vire o conteúdo com a parte de baixo para cima para descongelamento uniforme."),

        new(
            Id: "feijao",
            Nome: "Feijão",
            Alimento: "Feijão congelado",
            DuracaoTotalSegundos: 8 * 60,
            Potencia: 9,
            CaractereAquecimento: '°',
            Instrucoes:
                "Deixe o recipiente destampado; em recipientes de plástico, cuidado ao retirar pois podem perder resistência em altas temperaturas.")
    ];

    public static IReadOnlyList<ProgramaPreDefinido> Todos { get; } = Array.AsReadOnly(Itens);

    public static ProgramaPreDefinido? ObterPorId(string? id)
    {
        if (string.IsNullOrWhiteSpace(id)) return null;
        return Itens.FirstOrDefault(p =>
            string.Equals(p.Id, id.Trim(), StringComparison.OrdinalIgnoreCase));
    }
}
