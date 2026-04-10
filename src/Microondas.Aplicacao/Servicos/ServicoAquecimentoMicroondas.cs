using Microondas.Aplicacao.Formatacao;
using Microondas.Aplicacao.Persistencia;
using Microondas.Aplicacao.Programas;
using Microondas.Aplicacao.Tempo;
using Microondas.Dominio;

namespace Microondas.Aplicacao.Servicos;

public sealed class ServicoAquecimentoMicroondas : IServicoAquecimentoMicroondas
{
    private const char CaractereManual = '.';
    private readonly IRepositorioProgramasAquecimento _repositorioProgramas;
    private SessaoAquecimento? _sessao;
    private string _textoProgressoConcluido = "";
    private EstadoAquecimento _estado = EstadoAquecimento.Ocioso;

    public event EventHandler? EstadoAlterado;

    public ServicoAquecimentoMicroondas(IRepositorioProgramasAquecimento repositorioProgramas) =>
        _repositorioProgramas = repositorioProgramas;

    public EstadoAquecimento EstadoAtual => _estado;

    public string? MensagemValidacao { get; private set; }

    public int? SegundosRestantes => _sessao?.SegundosRestantes;

    public string TextoProgresso
    {
        get
        {
            if (_sessao != null)
            {
                if (_estado == EstadoAquecimento.EmExecucao || _estado == EstadoAquecimento.Pausado)
                    return _sessao.TextoProgressoParcial;
            }

            if (!string.IsNullOrEmpty(_textoProgressoConcluido))
                return _textoProgressoConcluido;

            return "";
        }
    }

    public int? PotenciaParaExibirNoCampo { get; private set; }

    public void LimparMensagemValidacao() => MensagemValidacao = null;

    public IReadOnlyList<ProgramaPreDefinido> ListarProgramasPreDefinidos() => CatalogoProgramasPreDefinidos.Todos;

    public bool AcionarIniciar(string? textoTempo, string? textoPotencia, string? idPrograma = null)
    {
        PotenciaParaExibirNoCampo = null;
        MensagemValidacao = null;

        if (_estado == EstadoAquecimento.Pausado)
        {
            Retomar();
            return true;
        }

        if (_estado == EstadoAquecimento.EmExecucao
            && _sessao != null
            && _sessao.PermiteAcrescentarTempo)
        {
            _sessao.AcrescentarTrintaSegundos();
            Notificar();
            return true;
        }

        if (_estado == EstadoAquecimento.EmExecucao)
        {
            MensagemValidacao = "Não é possível acrescentar tempo neste modo.";
            Notificar();
            return false;
        }

        return IniciarNovoCicloOuRapido(textoTempo, textoPotencia, idPrograma);
    }

    public void AcionarPausaOuCancelar()
    {
        MensagemValidacao = null;

        switch (_estado)
        {
            case EstadoAquecimento.Ocioso:
                break;
            case EstadoAquecimento.EmExecucao:
                _estado = EstadoAquecimento.Pausado;
                break;
            case EstadoAquecimento.Pausado:
                CancelarSessao();
                break;
        }

        Notificar();
    }

    public void ProcessarTick()
    {
        if (_estado != EstadoAquecimento.EmExecucao || _sessao == null)
            return;

        _sessao.TextoProgressoParcial = FormatadorProgressoAquecimento.AcrescentarGrupoPorSegundo(
            _sessao.TextoProgressoParcial,
            _sessao.Potencia,
            _sessao.CaractereProgresso);

        _sessao.SegundosRestantes--;

        if (_sessao.SegundosRestantes <= 0)
            ConcluirAquecimento();

        Notificar();
    }

    private bool IniciarNovoCicloOuRapido(string? textoTempo, string? textoPotencia, string? idPrograma)
    {
        var id = idPrograma?.Trim() ?? "";
        if (!string.IsNullOrEmpty(id))
        {
            var pre = CatalogoProgramasPreDefinidos.ObterPorId(id);
            if (pre != null)
            {
                return IniciarInterno(
                    pre.DuracaoTotalSegundos,
                    pre.Potencia,
                    OrigemPrograma.PreDefinido,
                    pre.CaractereAquecimento,
                    permiteAcrescentarTempo: false,
                    definirPotenciaParaCampo: pre.Potencia);
            }

            var pers = _repositorioProgramas.ObterPorId(id);
            if (pers != null)
            {
                return IniciarInterno(
                    pers.DuracaoTotalSegundos,
                    pers.Potencia,
                    OrigemPrograma.Personalizado,
                    pers.CaractereAquecimento,
                    permiteAcrescentarTempo: false,
                    definirPotenciaParaCampo: pers.Potencia);
            }

            MensagemValidacao = "Programa inválido.";
            Notificar();
            return false;
        }

        var t = textoTempo?.Trim() ?? "";
        var p = textoPotencia?.Trim() ?? "";

        if (string.IsNullOrEmpty(t) && string.IsNullOrEmpty(p))
            return IniciarInterno(30, 10, OrigemPrograma.InicioRapido, CaractereManual, true, definirPotenciaParaCampo: 10);

        if (string.IsNullOrEmpty(t))
        {
            MensagemValidacao = "Informe o tempo ou deixe tempo e potência vazios para início rápido.";
            Notificar();
            return false;
        }

        if (!TryParseTempo(t, out var bruto, out var msgTempo))
        {
            MensagemValidacao = msgTempo;
            Notificar();
            return false;
        }

        var segundos = NormalizadorTempoInformado.ParaSegundosTotais(bruto);
        if (!NormalizadorTempoInformado.EstaNoIntervaloPermitidoAposNormalizacao(segundos))
        {
            MensagemValidacao = "Informe um tempo entre 1 segundo e 2 minutos.";
            Notificar();
            return false;
        }

        int potencia;
        if (string.IsNullOrEmpty(p))
        {
            potencia = 10;
            PotenciaParaExibirNoCampo = 10;
        }
        else if (!TryParsePotenciaInformada(p, out potencia, out var msgPot))
        {
            MensagemValidacao = msgPot;
            Notificar();
            return false;
        }

        return IniciarInterno(segundos, potencia, OrigemPrograma.Manual, CaractereManual, true);
    }

    private bool IniciarInterno(
        int segundosTotais,
        int potencia,
        OrigemPrograma origem,
        char caractereProgresso,
        bool permiteAcrescentarTempo,
        int? definirPotenciaParaCampo = null)
    {
        _textoProgressoConcluido = "";
        if (definirPotenciaParaCampo is int potCampo)
            PotenciaParaExibirNoCampo = potCampo;
        else if (origem == OrigemPrograma.InicioRapido)
            PotenciaParaExibirNoCampo = 10;

        _sessao = new SessaoAquecimento(
            segundosTotais,
            potencia,
            caractereProgresso,
            permiteAcrescentarTempo,
            origem);
        _estado = EstadoAquecimento.EmExecucao;
        Notificar();
        return true;
    }

    private void Retomar()
    {
        if (_sessao == null) return;
        _estado = EstadoAquecimento.EmExecucao;
        Notificar();
    }

    private void CancelarSessao()
    {
        _sessao = null;
        _estado = EstadoAquecimento.Ocioso;
        _textoProgressoConcluido = "";
        Notificar();
    }

    private void ConcluirAquecimento()
    {
        if (_sessao == null) return;

        _textoProgressoConcluido = FormatadorProgressoAquecimento.ComFraseFinal(_sessao.TextoProgressoParcial);
        _sessao = null;
        _estado = EstadoAquecimento.Ocioso;
    }

    private static bool TryParseTempo(string texto, out int valor, out string? erro)
    {
        erro = null;
        valor = 0;
        if (!int.TryParse(texto, out var v) || v <= 0)
        {
            erro = "Tempo inválido. Use um número inteiro de segundos.";
            return false;
        }

        valor = v;
        return true;
    }

    private static bool TryParsePotenciaInformada(string texto, out int potencia, out string? erro)
    {
        erro = null;
        potencia = 0;
        if (!int.TryParse(texto, out var p))
        {
            erro = "Potência inválida. Use um número entre 1 e 10.";
            return false;
        }

        if (p is < 0 or > 10)
        {
            erro = "Potência deve estar entre 1 e 10.";
            return false;
        }

        if (p == 0)
        {
            erro = "Potência zero não é permitida. Deixe em branco para usar 10.";
            return false;
        }

        potencia = p;
        return true;
    }

    private void Notificar() => EstadoAlterado?.Invoke(this, EventArgs.Empty);
}
