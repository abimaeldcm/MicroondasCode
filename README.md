# Microondas

Solução .NET 9 com **Blazor Web App** (interatividade **Server**), camada **Dominio**, **Aplicacao** e testes **xUnit**.

## Estrutura

| Projeto | Descrição |
|---------|-----------|
| `src/Microondas.Dominio` | Enums e futuras entidades |
| `src/Microondas.Aplicacao` | Serviços e regras de negócio |
| `src/Microondas.Web` | Interface Blazor |
| `tests/Microondas.Testes` | Testes unitários do negócio |

## Executar

```bash
cd src/Microondas.Web
dotnet run
```

## Testes

```bash
dotnet test
```

Consulte `../checklist-microondas.md` e `../guia-implementacao-microondas.md` na pasta pai `tests`.
