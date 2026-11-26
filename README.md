# AlisLoc — Sistema de Gestão de Locações e Contratos

Plataforma local-first em **C# / .NET 8** com **ASP.NET Core Web API**, **Entity Framework Core**, **SQLite** (lisloc.db) e interface web (wwwroot/index.html) para gestão de contratos, parcelas, multas e juros por atraso, reajuste anual, impostos (IPTU), cobrança de água à parte, balanço contábil, despesas, histórico de auditoria e geração de contratos em .DOCX.

## Arquitetura do Projeto

- AlisLoc.Domain: Entidades de domínio (Contrato, Parcela, Imovel, Locador, Locatario, ImpostoContrato, AguaContrato, DespesaImovel, HistoricoModificacao) e regras de cálculo de locação.
- AlisLoc.Infrastructure: AlisLocDbContext (EF Core + SQLite), migrations e geração de documentos em .DOCX.
- AlisLoc.Api: Controllers (ContratosController, CadastrosController, ImpostosController, AguasController, DespesasController) e interface em wwwroot/index.html.
- AlisLoc.Tests: Testes unitários das regras de locação.

## Funcionalidades

- **Contratos e Parcelas**: Cadastro de locador, imóvel e locatário, geração de parcelas, baixa por PIX ou Dinheiro, edição, reajuste percentual e aviso de renovação.
- **Impostos (IPTU) e Água à Parte**: Lançamento de IPTU em 1x, 2x ou 3x e controle de cobranças mensais de água com status de pagamento e baixa rápida.
- **Balanço, Despesas e Auditoria**: Consolidação financeira por ano ou histórico completo, registro de despesas por imóvel, trilha de modificações (X-Usuario) e download de contrato em .DOCX.

## Como Executar Localmente

1. Aplique as migrations no banco SQLite local:
   dotnet ef database update --project AlisLoc.Infrastructure --startup-project AlisLoc.Api
2. Inicie a API:
   dotnet run --project AlisLoc.Api
3. Acesse no navegador: http://localhost:5021