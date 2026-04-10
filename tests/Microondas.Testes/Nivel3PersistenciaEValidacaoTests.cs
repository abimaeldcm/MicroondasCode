using Microondas.Aplicacao.Persistencia;
using Microondas.Aplicacao.Programas;
using Microondas.Dominio;
using Microsoft.Extensions.Options;

namespace Microondas.Testes;

public class ValidadorProgramaPersonalizadoTests
{
    private sealed class RegistroPermissivo : IRegistroCaracteresAquecimento
    {
        public bool CaractereEstaDisponivel(char caractere, Guid? ignorarIdPersonalizado = null) => true;
    }

    [Fact]
    public void Rejeita_Ponto()
    {
        var p = new ProgramaPersonalizado(Guid.NewGuid(), "A", "B", 60, 5, '.', null);
        Assert.NotNull(ValidadorProgramaPersonalizado.Validar(p, new RegistroPermissivo()));
    }

    [Fact]
    public void Rejeita_Char_De_PreDefinido()
    {
        var reg = new RegistroCaracteresAquecimento(new RepositorioProgramasVazio());
        var p = new ProgramaPersonalizado(Guid.NewGuid(), "A", "B", 60, 5, '*', null);
        Assert.NotNull(ValidadorProgramaPersonalizado.Validar(p, reg));
    }

    [Fact]
    public void Rejeita_Caractere_Duplicado_Noutro_Personalizado()
    {
        var existente = new ProgramaPersonalizado(Guid.NewGuid(), "X", "Y", 30, 2, '$', null);
        var reg = new RegistroCaracteresAquecimento(new RepositorioMemoriaFixa([existente]));
        var novo = new ProgramaPersonalizado(Guid.NewGuid(), "A", "B", 40, 3, '$', null);
        Assert.NotNull(ValidadorProgramaPersonalizado.Validar(novo, reg));
    }
}

public class RepositorioProgramasJsonTests
{
    [Fact]
    public void Salvar_E_ObterTodos_Roundtrip()
    {
        var path = Path.Combine(Path.GetTempPath(), $"micro-test-{Guid.NewGuid():N}.json");
        try
        {
            var op = Options.Create(new OpcoesPersistenciaProgramas { CaminhoArquivoJson = path });
            var repo = new RepositorioProgramasJson(op);
            var id = Guid.NewGuid();
            var lista = new[] { new ProgramaPersonalizado(id, "N", "Al", 120, 4, '%', "dica") };
            repo.Salvar(lista);
            var repo2 = new RepositorioProgramasJson(Options.Create(new OpcoesPersistenciaProgramas { CaminhoArquivoJson = path }));
            var lidos = repo2.ObterTodos();
            Assert.Single(lidos);
            Assert.Equal(id, lidos[0].Id);
            Assert.Equal('%', lidos[0].CaractereAquecimento);
            Assert.Equal("dica", lidos[0].Instrucoes);
        }
        finally
        {
            if (File.Exists(path))
                File.Delete(path);
        }
    }
}
