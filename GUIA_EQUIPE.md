# Guia da equipe (uso interno, não precisa entregar)

## Divisão

| Pessoa | Parte | Arquivos principais |
|---|---|---|
| Livia | MVC | `Models/`, `Data/`, `Controllers/`, `Views/` (menos o visual) |
| Sophi | Estilo (CSS) | `wwwroot/css/site.css`, `Views/Shared/_Layout.cshtml` e `.css` |
| Vitória | Hash de senha e sessões | `Services/SenhaService.cs`, `Program.cs` (bloco de sessão), `Filters/RequerLoginAttribute.cs`, `AccountController.cs` |

Cada um mexe só nos próprios arquivos para não dar conflito no Git. Se precisar mexer no de outra pessoa, avise antes.

## Combinados (não quebrar)

**Sophi**
- O HTML usa classes do Bootstrap (`btn`, `table`, `form-control`, `alert`, `row`, `col-md-*`), então dá para estilizar em cima delas ou trocar por classes próprias.
- Não mexer nos atributos `asp-*` nem nos `name`/`id` dos campos: é isso que liga a tela ao controller.
- O Bootstrap e o jQuery já estão em `wwwroot/lib` e o layout já aponta para eles. O visual atual é o padrão do Bootstrap.
- Barras do resumo do mês: classe `barra-categoria` em `Views/Home/Index.cshtml` (hoje com estilo inline simples).

**Vitória**
- Trabalho exige **Argon2**. Hoje o `SenhaService` usa PBKDF2 só para o sistema funcionar. Trocar o corpo de `Hash()` e `Verificar()` por Argon2 (por exemplo com o pacote NuGet `Konscious.Security.Cryptography.Argon2` ou `Isopoh.Cryptography.Argon2`). Quem usa é só a interface `ISenhaService`, então nada mais muda.
- Depois de trocar o algoritmo, usuários criados antes não conseguem mais logar (hash antigo). Basta cadastrar de novo ou limpar a tabela `Usuarios`.
- Contrato da sessão: no login guarda `"UsuarioId"` (int) e `"UsuarioNome"` (string); todos os controllers leem `UsuarioId` daí. Se mudar o nome da chave, mudar também em `Filters/RequerLoginAttribute.cs`, `Controllers/AppController.cs`, `HomeController.cs` e `_Layout.cshtml`.
- Dá para reforçar: cookie `Secure`, tempo de sessão, mensagem genérica de erro no login (já está), proteção contra tentativas repetidas.

**Livia**
- Qualquer mudança de model exige nova migration (ver README).
- Não incluir o `_ValidationScriptsPartial` nos formulários: o jQuery Validate recusa valores com vírgula (10,50). A validação já é feita no servidor.
- Quando precisar de uma nova tela, criar controller herdando de `AppController` (já vem com login obrigatório).

## O que ainda falta (itens da proposta)

Orçamento mensal por categoria, metas de economia, exportar CSV e gráficos (Chart.js) no resumo.
Os requisitos mínimos do PDF já são atendidos pelo que existe, então esses itens são extras.
