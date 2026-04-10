using System.Text.Json;
using Microondas.Dominio;
using Microsoft.Extensions.Options;

namespace Microondas.Aplicacao.Persistencia;

/// <summary>Persistência em arquivo JSON via <see cref="System.Text.Json"/>.</summary>
public sealed class RepositorioProgramasJson : IRepositorioProgramasAquecimento
{
    private static readonly JsonSerializerOptions JsonOpts = new()
    {
        WriteIndented = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    private readonly string _caminho;
    private readonly object _lock = new();

    public RepositorioProgramasJson(IOptions<OpcoesPersistenciaProgramas> opcoes)
    {
        _caminho = opcoes.Value.CaminhoArquivoJson
            ?? throw new InvalidOperationException("Persistência: CaminhoArquivoJson não configurado.");
        if (string.IsNullOrWhiteSpace(_caminho))
            throw new InvalidOperationException("Persistência: CaminhoArquivoJson vazio.");
    }

    public IReadOnlyList<ProgramaPersonalizado> ObterTodos()
    {
        lock (_lock)
        {
            if (!File.Exists(_caminho))
                return [];

            var json = File.ReadAllText(_caminho);
            var dto = JsonSerializer.Deserialize<PersistenciaProgramasArquivoDto>(json, JsonOpts);
            if (dto?.Programas == null || dto.Programas.Count == 0)
                return [];

            return dto.Programas;
        }
    }

    public ProgramaPersonalizado? ObterPorId(string? id)
    {
        if (string.IsNullOrWhiteSpace(id) || !Guid.TryParse(id.Trim(), out var g))
            return null;
        return ObterTodos().FirstOrDefault(p => p.Id == g);
    }

    public void Salvar(IReadOnlyList<ProgramaPersonalizado> programas)
    {
        lock (_lock)
        {
            var dir = Path.GetDirectoryName(_caminho);
            if (!string.IsNullOrEmpty(dir))
                Directory.CreateDirectory(dir);

            var dto = new PersistenciaProgramasArquivoDto
            {
                SchemaVersion = 1,
                Programas = programas.ToList()
            };

            File.WriteAllText(_caminho, JsonSerializer.Serialize(dto, JsonOpts));
        }
    }
}
