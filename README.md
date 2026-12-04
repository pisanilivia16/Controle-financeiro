# Controle Financeiro Pessoal

Projeto final de Programação Web III (DS-PI). Sistema web para registrar receitas e despesas,
organizar por conta e categoria e acompanhar o resumo do mês.

**Tecnologias:** C# / ASP.NET Core MVC (.NET 10), Entity Framework Core com Migrations, SQL Server (LocalDB),
HTML, CSS e JavaScript nas views `.cshtml`, hash de senha com Argon2 e controle de acesso por sessão.

## Como rodar

Pré-requisitos: .NET SDK 10 e SQL Server LocalDB (vem com o Visual Studio) ou outro SQL Server.

1. Se precisar, ajuste a string de conexão em `ProjetoInicio/appsettings.json` (`ConnectionStrings:Padrao`).
2. Instale a ferramenta do EF (uma vez só): `dotnet tool install --global dotnet-ef`
3. Dentro da pasta `ProjetoInicio`, crie o banco:
   ```
   dotnet ef migrations add Inicial
   dotnet ef database update
   ```
   (No Visual Studio: Package Manager Console → `Add-Migration Inicial` e `Update-Database`.)
4. Rode: `dotnet run` e abra o endereço mostrado no terminal.
5. Clique em **Criar conta**, entre e use o sistema. O cadastro já cria uma conta "Carteira" e categorias básicas.

> A migration `Inicial` deve ser criada uma vez por quem alterar os models e commitada no repositório.
> Quando um model mudar, crie outra: `dotnet ef migrations add NomeDaMudanca` e `dotnet ef database update`.

## Funcionalidades

- Cadastro, login e logout
- Contas (carteira, conta corrente, poupança, cartão) com saldo atual
- Categorias de receita e despesa
- Lançamentos de receitas e despesas, com filtros e exportação em CSV
- Orçamento mensal por categoria, com aviso ao se aproximar ou passar do limite
- Metas de economia com barra de progresso
- Resumo do mês com gráficos (Chart.js)

## Estrutura (MVC)

| Pasta | O que tem |
|---|---|
| `Models/` | Entidades (Usuario, ContaFinanceira, Categoria, Lancamento, Orcamento, Meta) e view models |
| `Data/` | `AppDbContext` (Entity Framework) |
| `Controllers/` | Account (login/cadastro), Home (resumo), Contas, Categorias, Lancamentos, Orcamentos, Metas |
| `Views/` | Telas `.cshtml` de cada controller |
| `Services/` | Hash de senha (`ISenhaService` / `SenhaService`) |
| `Filters/` | `RequerLogin`: bloqueia acesso por URL sem login |

## Segurança

- Senhas guardadas apenas como hash (Argon2), nunca em texto puro.
- Páginas internas exigem login (sessão); acessar por URL sem login redireciona para o login.
- Cada usuário só enxerga e altera os próprios dados (todas as consultas filtram por usuário).
- Formulários com token anti-CSRF; entradas validadas no servidor; consultas via Entity Framework (parametrizadas).
