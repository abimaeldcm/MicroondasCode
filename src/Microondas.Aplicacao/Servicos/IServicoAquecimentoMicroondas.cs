using Microondas.Dominio;

namespace Microondas.Aplicacao.Servicos;

/// <summary>
/// Contrato da camada de aplicação — manual, início rápido, pré-definidos e personalizados persistidos (Níveis 1–3).
/// </summary>
public interface IServicoAquecimentoMicroondas
{
    event EventHandler? EstadoAlterado;

    EstadoAquecimento EstadoAtual { get; }

    /// <summary>Mensagem de validação da última ação (tempo/potência inválidos).</summary>
    string? MensagemValidacao { get; }

    /// <summary>Segundos restantes no ciclo atual (durante execução ou pausa); null se ocioso.</summary>
    int? SegundosRestantes { get; }

    /// <summary>Texto de progresso: durante execução/pausa parcial; ao concluir inclui a frase final.</summary>
    string TextoProgresso { get; }

    /// <summary>Após iniciar com potência vazia, reflete 10 para sincronizar o campo na UI.</summary>
    int? PotenciaParaExibirNoCampo { get; }

    void LimparMensagemValidacao();

    /// <summary>
    /// Início rápido se ambos vazios e sem id; resume se pausado; +30 s se em execução (manual/início rápido);
    /// programa do fabricante (id do catálogo) ou personalizado (GUID) se <paramref name="idPrograma"/> válido; manual se ocioso.
    /// </summary>
    bool AcionarIniciar(string? textoTempo, string? textoPotencia, string? idPrograma = null);

    /// <summary>Catálogo imutável dos cinco programas do fabricante.</summary>
    IReadOnlyList<ProgramaPreDefinido> ListarProgramasPreDefinidos();

    /// <summary>Pausa → cancela conforme estado (Nível 1).</summary>
    void AcionarPausaOuCancelar();

    /// <summary>Um segundo de aquecimento (apenas em execução).</summary>
    void ProcessarTick();
}
