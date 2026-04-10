using Microondas.Aplicacao.Persistencia;
using Microondas.Aplicacao.Programas;
using Microondas.Aplicacao.Servicos;
using Microondas.Web.Components;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

var caminhoRelOuAbs = builder.Configuration["PersistenciaProgramas:CaminhoArquivoJson"]
    ?? "Data/programas-personalizados.json";
var caminhoJson = Path.IsPathRooted(caminhoRelOuAbs)
    ? caminhoRelOuAbs
    : Path.Combine(builder.Environment.ContentRootPath, caminhoRelOuAbs);
builder.Services.Configure<OpcoesPersistenciaProgramas>(o => o.CaminhoArquivoJson = caminhoJson);

builder.Services.AddSingleton<IRepositorioProgramasAquecimento, RepositorioProgramasJson>();
builder.Services.AddScoped<IRegistroCaracteresAquecimento, RegistroCaracteresAquecimento>();
builder.Services.AddScoped<IServicoAquecimentoMicroondas, ServicoAquecimentoMicroondas>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
}


app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
