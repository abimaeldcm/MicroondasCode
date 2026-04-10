using Microondas.Aplicacao.Persistencia;
using Microondas.Aplicacao.Programas;
using Microondas.Aplicacao.Servicos;
using Microondas.Dominio;

namespace Microondas.Testes;

public class ServicoAquecimentoMicroondasTests
{
    private static ServicoAquecimentoMicroondas NovoServico(IRepositorioProgramasAquecimento? repo = null) =>
        new(repo ?? new RepositorioProgramasVazio());

    [Fact]
    public void EstadoInicial_EhOcioso()
    {
        var servico = NovoServico();
        Assert.Equal(EstadoAquecimento.Ocioso, servico.EstadoAtual);
    }

    [Fact]
    public void Inicio_Rapido_30s_Potencia_10()
    {
        var s = NovoServico();
        Assert.True(s.AcionarIniciar("", ""));
        Assert.Equal(EstadoAquecimento.EmExecucao, s.EstadoAtual);
        Assert.Equal(30, s.SegundosRestantes);
    }

    [Fact]
    public void Inicio_Com_90_Segundos_Normalizados()
    {
        var s = NovoServico();
        Assert.True(s.AcionarIniciar("90", "5"));
        Assert.Equal(90, s.SegundosRestantes);
    }

    [Fact]
    public void Potencia_Vazia_Usa_10()
    {
        var s = NovoServico();
        Assert.True(s.AcionarIniciar("10", ""));
        Assert.Equal(10, s.PotenciaParaExibirNoCampo);
    }

    [Fact]
    public void EmExecucao_Segundo_Iniciar_Acrescenta_30()
    {
        var s = NovoServico();
        s.AcionarIniciar("10", "5");
        Assert.Equal(10, s.SegundosRestantes);
        s.AcionarIniciar("", "");
        Assert.Equal(40, s.SegundosRestantes);
    }

    [Fact]
    public void Pausa_Retoma_Cancelar()
    {
        var s = NovoServico();
        s.AcionarIniciar("5", "2");
        s.AcionarPausaOuCancelar();
        Assert.Equal(EstadoAquecimento.Pausado, s.EstadoAtual);
        s.AcionarIniciar("", "");
        Assert.Equal(EstadoAquecimento.EmExecucao, s.EstadoAtual);
        s.AcionarPausaOuCancelar();
        s.AcionarPausaOuCancelar();
        Assert.Equal(EstadoAquecimento.Ocioso, s.EstadoAtual);
    }

    [Fact]
    public void ProcessarTick_Reduz_Segundos_E_Progresso()
    {
        var s = NovoServico();
        s.AcionarIniciar("2", "2");
        s.ProcessarTick();
        Assert.Equal(1, s.SegundosRestantes);
        Assert.Contains("..", s.TextoProgresso);
        s.ProcessarTick();
        Assert.Equal(EstadoAquecimento.Ocioso, s.EstadoAtual);
        Assert.Contains("concluído", s.TextoProgresso, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void Manual_Acima_De_2_Minutos_Recusa()
    {
        var s = NovoServico();
        Assert.False(s.AcionarIniciar("121", "5"));
        Assert.Contains("2 minutos", s.MensagemValidacao, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void PreDefinido_Pipoca_Ignora_Campos_E_Usa_Catalogo()
    {
        var s = NovoServico();
        Assert.True(s.AcionarIniciar("10", "10", "pipoca"));
        Assert.Equal(3 * 60, s.SegundosRestantes);
    }

    [Fact]
    public void PreDefinido_EmExecucao_Segundo_Iniciar_Nao_Acrescenta_30()
    {
        var s = NovoServico();
        s.AcionarIniciar("", "", "pipoca");
        Assert.Equal(180, s.SegundosRestantes);
        Assert.False(s.AcionarIniciar("", "", "pipoca"));
        Assert.Equal(180, s.SegundosRestantes);
        Assert.Contains("acrescentar", s.MensagemValidacao, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void ProcessarTick_PreDefinido_Usa_Caractere_Do_Programa()
    {
        var pipoca = CatalogoProgramasPreDefinidos.ObterPorId("pipoca")!;
        var s = NovoServico();
        s.AcionarIniciar("", "", "pipoca");
        s.ProcessarTick();
        var esperado = new string(pipoca.CaractereAquecimento, pipoca.Potencia);
        Assert.Contains(esperado, s.TextoProgresso);
    }

    [Fact]
    public void Personalizado_Inicia_Com_Duracao_Do_Repositorio()
    {
        var id = Guid.NewGuid();
        var prog = new ProgramaPersonalizado(id, "Teste", "Arroz", 200, 5, '%', null);
        var repoLeitura = new RepositorioMemoriaFixa([prog]);
        var s = new ServicoAquecimentoMicroondas(repoLeitura);
        Assert.True(s.AcionarIniciar("1", "1", id.ToString()));
        Assert.Equal(200, s.SegundosRestantes);
    }

    [Fact]
    public void Personalizado_Sem_Mais_30_Durante_Execucao()
    {
        var id = Guid.NewGuid();
        var prog = new ProgramaPersonalizado(id, "T", "A", 60, 3, '%', null);
        var repo = new RepositorioMemoriaFixa([prog]);
        var s = new ServicoAquecimentoMicroondas(repo);
        s.AcionarIniciar("", "", id.ToString());
        Assert.False(s.AcionarIniciar("", "", id.ToString()));
        Assert.Equal(60, s.SegundosRestantes);
    }
}

/// <summary>Repositório em memória para testes (leitura fixa após construção).</summary>
public sealed class RepositorioMemoriaFixa : IRepositorioProgramasAquecimento
{
    private readonly List<ProgramaPersonalizado> _lista;

    public RepositorioMemoriaFixa(IReadOnlyList<ProgramaPersonalizado> inicial) =>
        _lista = inicial.ToList();

    public IReadOnlyList<ProgramaPersonalizado> ObterTodos() => _lista;

    public ProgramaPersonalizado? ObterPorId(string? id) =>
        Guid.TryParse(id, out var g) ? _lista.FirstOrDefault(p => p.Id == g) : null;

    public void Salvar(IReadOnlyList<ProgramaPersonalizado> programas)
    {
        _lista.Clear();
        _lista.AddRange(programas);
    }
}

public class CatalogoProgramasPreDefinidosTests
{
    [Fact]
    public void Cinco_Programas_Caracteres_Unicos_E_Diferente_De_Ponto()
    {
        var todos = CatalogoProgramasPreDefinidos.Todos;
        Assert.Equal(5, todos.Count);
        var chars = todos.Select(p => p.CaractereAquecimento).ToList();
        Assert.All(chars, c => Assert.NotEqual('.', c));
        Assert.Equal(chars.Count, chars.Distinct().Count());
    }
}
