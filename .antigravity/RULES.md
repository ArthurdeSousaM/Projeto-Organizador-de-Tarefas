# RULES.md — Regras e Convenções de Código

> A IA deve sempre seguir estas regras ao gerar ou modificar código neste projeto.

---

## Linguagem e Framework

- Use **C# 12** com **Blazor WebAssembly (.NET 8)**
- Use **nullable reference types** habilitado (`<Nullable>enable</Nullable>`)
- Use **file-scoped namespaces**: `namespace TaskManager.Models;`
- Prefira **primary constructors** e **record types** apenas quando aplicável a DTOs simples
- Não use bibliotecas externas sem aprovação — o projeto usa apenas pacotes do .NET SDK padrão

---

## Nomenclatura

| Tipo | Convenção | Exemplo |
|---|---|---|
| Classes | PascalCase | `ProjectService` |
| Interfaces | IPascalCase | `IStorageService` |
| Métodos | PascalCase | `GetProjectsAsync` |
| Propriedades | PascalCase | `DueDate` |
| Campos privados | _camelCase | `_storageService` |
| Parâmetros | camelCase | `projectId` |
| Variáveis locais | camelCase | `taskList` |
| Componentes Razor | PascalCase | `TaskCard.razor` |
| Parâmetros de componente | PascalCase | `[Parameter] Project Project` |
| Constantes | UPPER_SNAKE | `STORAGE_KEY` |

---

## Estrutura de Arquivos

- **Models/** → apenas classes e enums de domínio, sem lógica
- **Services/** → toda a lógica de negócio e acesso a dados
- **Pages/** → apenas páginas com rota `@page`, sem lógica pesada
- **Components/** → componentes reutilizáveis sem rota
- Não misture responsabilidades: páginas chamam serviços, não localStorage diretamente

---

## Componentes Razor

- Todo parâmetro obrigatório deve ter `[Parameter]`
- Use `EventCallback` (não `Action`) para eventos de componente
- Use `@code { }` no final do arquivo razor
- Separe o HTML do C# claramente — evite lógica complexa inline no HTML
- Prefira `@if`, `@foreach` limpos com variáveis nomeadas

```razor
<!-- ✅ Correto -->
@foreach (var task in project.Tasks.Where(t => t.Status != TaskStatus.Done))
{
    <TaskCard Task="task" ... />
}

<!-- ❌ Evitar — lógica inline complexa demais -->
@foreach (var t in proj.Tasks.OrderBy(x => x.Priority).Where(x => x.Status != Models.TaskStatus.Done).Take(5))
```

---

## Async / Await

- Todo acesso ao localStorage deve ser `async/await`
- Métodos que chamam serviços em `OnInitializedAsync` devem usar `await`
- Após modificar dados, sempre chame `StateHasChanged()` se necessário

```csharp
// ✅ Correto
protected override async Task OnInitializedAsync()
{
    projects = await _projectService.GetProjectsAsync();
}
```

---

## Tratamento de Nulos

- Use o operador `?` e `??` consistentemente
- Nunca use `!` (null-forgiving) sem justificativa em comentário
- Valide parâmetros obrigatórios no início dos métodos de serviço

```csharp
// ✅ Correto
var project = projects.FirstOrDefault(p => p.Id == id);
if (project is null) return;
```

---

## CSS e Estilo

- Use **variáveis CSS** definidas em `app.css` — não use cores hardcoded nos componentes
- Use classes semânticas: `.btn-danger`, `.badge-high`, `.card`
- Estilos específicos de componente podem estar em `<style>` no próprio `.razor`
- Não use `style=""` inline, exceto para a cor dinâmica do projeto (border-color do card)

```razor
<!-- ✅ Permitido — cor dinâmica do projeto -->
<div class="project-card" style="border-left-color: @Project.Color">
```

---

## Validação

- Valide no componente antes de chamar o serviço
- Exiba mensagens de erro próximas ao campo, não em alert/console
- Não desabilite o botão salvar — mostre o erro após tentativa

---

## Comentários

- Comente apenas o **porquê**, não o **o quê**
- Métodos públicos de serviço podem ter XML doc comments (`///`)
- Não deixe código comentado no repositório

---

## O que NÃO fazer

- ❌ Não use `HttpClient` — não há backend
- ❌ Não use `JSRuntime.InvokeVoidAsync` diretamente nas páginas — use `LocalStorageService`
- ❌ Não crie lógica de negócio dentro de componentes Razor
- ❌ Não use `Thread.Sleep` ou código bloqueante
- ❌ Não instancie `Guid.NewGuid()` fora dos construtores/factories de modelo
