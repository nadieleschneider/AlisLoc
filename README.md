# AlisLoc — Sistema de Gestão de Locações e Contratos

Plataforma **local-first** desenvolvida em **C# / .NET 8** com **ASP.NET Core Web API**, **Entity Framework Core**, **SQLite** (`alisloc.db`) e interface web em **HTML, CSS e JavaScript** (`wwwroot/index.html`) para administrar contratos de locação, parcelas mensais, encargos por atraso, reajuste anual, impostos (IPTU), cobranças de água à parte, balanço contábil, despesas de manutenção, trilha de auditoria e emissão de contratos em **`.DOCX`**.

## Visão Geral e Propósito

O **AlisLoc** automatiza a rotina de gestão imobiliária com foco em **autonomia local, privacidade dos dados e rastreabilidade**:

* Centraliza cadastros, parcelas, cobranças complementares (IPTU e água), despesas e balanço financeiro em um banco SQLite local.
* Calcula automaticamente multa e juros proporcionais aos dias de atraso para parcelas vencidas e em aberto.
* Aplica reajustes percentuais anuais sobre parcelas pendentes e exibe alertas antecipados para renovação de contratos.
* Registra o usuário responsável pelas operações via cabeçalho de auditoria (`X-Usuario`) e gera contratos formatados em **`.DOCX`**.

## Arquitetura do Projeto

O sistema é dividido em camadas com separação de responsabilidades e testes unitários:

```text
AlisLoc/
├── AlisLoc.Domain/           # Entidades de domínio e regras de cálculo de locação
│   ├── Entities/             # Contrato, Parcela, Imovel, Locador, Locatario,
│   │                         # ImpostoContrato, AguaContrato, DespesaImovel, HistoricoModificacao
│   └── Services/             # Regras e serviços de cálculo financeiro/contratual
├── AlisLoc.Infrastructure/   # Persistência e geração de documentos
│   ├── Data/                 # AlisLocDbContext (EF Core + SQLite)
│   ├── Migrations/           # Histórico de migrações do banco de dados
│   └── Services/             # Geração de contratos em formato .DOCX
├── AlisLoc.Api/              # API REST em ASP.NET Core e frontend estático
│   ├── Controllers/          # ContratosController, CadastrosController, ImpostosController,
│   │                         # AguasController, DespesasController
│   └── wwwroot/index.html    # Interface web completa (contratos, IPTU, água, balanço, despesas, histórico)
└── AlisLoc.Tests/            # Testes unitários das regras de cálculo

Principais Funcionalidades
Gestão de Contratos e Parcelas: Cadastro de locador, imóvel e locatário, geração automática das parcelas mensais, seleção de parcela por contrato, baixa com data e forma de pagamento (PIX ou Dinheiro), edição contratual, reajuste percentual e aviso de renovação.

Multas e Juros por Atraso: Cálculo dinâmico de multa e juros com base nos dias de atraso de parcelas não pagas.

Impostos (IPTU) e Água à Parte: Lançamento de IPTU anual em 1x, 2x ou 3x e controle de cobranças mensais de água com filtro por mês, status de pagamento, baixa rápida e integração com o balanço e os cards de contrato.

Balanço Contábil e Despesas: Consolidação financeira por ano ou em todo o histórico acumulado (receitas previstas, aluguéis recebidos, IPTU e água recebidos, despesas por imóvel e resultado líquido), com modo de simulação e impressão/PDF.

Auditoria e Exportação .DOCX: Registro de modificações com identificação de usuário (X-Usuario) e download de contrato em .DOCX.

## Endpoints da API

* **Contratos** (`/api/Contratos`): Listagem, criação, edição, reajuste, baixa de parcelas, `.DOCX` e histórico
* **Cadastros** (`/api/Cadastros`): Cadastro de locadores, imóveis e locatários
* **Impostos** (`/api/Impostos`): Lançamento, consulta, baixa e exclusão de parcelas de imposto
* **Água** (`/api/Aguas`): Lançamento, consulta, baixa e exclusão de cobranças de água
* **Despesas** (`/api/Despesas`): Registro e listagem de despesas por imóvel

Como Executar Localmente
Pré-requisitos
.NET 8 SDK

Passos
Clone o repositório:
git clone [https://github.com/nadieleschneider/AlisLoc.git](https://github.com/nadieleschneider/AlisLoc.git)
cd AlisLoc
Restaure as dependências e aplique as migrações no banco SQLite local:

Bash
dotnet restore AlisLoc.sln
dotnet ef database update --project AlisLoc.Infrastructure --startup-project AlisLoc.Api
Execute os testes unitários:

Bash
dotnet test AlisLoc.sln
Inicie a API:

Bash
dotnet run --project AlisLoc.Api
Acesse no navegador:
Abra http://localhost:5021 (ou a URL exibida no terminal).