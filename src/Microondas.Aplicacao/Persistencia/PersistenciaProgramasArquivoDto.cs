using Microondas.Dominio;

namespace Microondas.Aplicacao.Persistencia;

/// <summary>Envelope do arquivo JSON (opcional evolução de esquema).</summary>
public sealed class PersistenciaProgramasArquivoDto
{
    public int SchemaVersion { get; set; } = 1;

    public List<ProgramaPersonalizado> Programas { get; set; } = [];
}
