# PLAN.md — Plano de Arquitetura e Entrega

## Stack Tecnológica

| Camada | Tecnologia |
|---|---|
| Framework | Blazor WebAssembly (.NET 8) |
| Linguagem | C# 12 |
| Estilo | CSS puro (sem frameworks externos) |
| Persistência | localStorage via JS Interop |
| Serialização | System.Text.Json |
| Testes | (fora do escopo v1) |

---

## Estrutura de Pastas

```
TaskManager/
├── TaskManager.csproj
├── Program.cs
├── App.razor
├── wwwroot/
│   ├── index.html
│   ├── css/
│   │   └── app.css
│   └── js/
│       └── storage.js          ← funções JS para localStorage
├── Models/
│   ├── Project.cs              ← modelo de projeto
│   ├── TaskItem.cs             ← modelo de tarefa
│   ├── Priority.cs             ← enum de prioridade
│   └── TaskStatus.cs           ← enum de status
├── Services/
│   ├── IStorageService.cs      ← interface do serviço de storage
│   ├── LocalStorageService.cs  ← implementação com JS Interop
│   └── ProjectService.cs       ← lógica de negócio de projetos/tarefas
├── Pages/
│   ├── Dashboard.razor         ← rota: /
│   ├── ProjectDetail.razor     ← rota: /projeto/{id}
│   ├── ProjectForm.razor       ← rota: /projeto/novo e /projeto/{id}/editar
└── Components/
    ├── ProjectCard.razor        ← card de projeto no dashboard
    ├── TaskCard.razor           ← card de tarefa individual
    ├── TaskForm.razor           ← modal/formulário de criação e edição de tarefa
    ├── ConfirmDialog.razor      ← modal de confirmação genérico
    ├── PriorityBadge.razor      ← badge visual de prioridade
    └── StatusBadge.razor        ← badge visual de status
```

---

## Modelos de Dados

### Project
```csharp
public class Project
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string? Description { get; set; }
    public string Color { get; set; }       // hex: "#3B82F6"
    public DateTime? DueDate { get; set; }
    public DateTime CreatedAt { get; set; }
    public List<TaskItem> Tasks { get; set; } = new();
}
```

### TaskItem
```csharp
public class TaskItem
{
    public Guid Id { get; set; }
    public Guid ProjectId { get; set; }
    public string Title { get; set; }
    public string? Description { get; set; }
    public Priority Priority { get; set; }
    public TaskStatus Status { get; set; }
    public DateTime? DueDate { get; set; }
    public DateTime CreatedAt { get; set; }
}
```

### Enums
```csharp
public enum Priority { Low, Medium, High }
public enum TaskStatus { Todo, InProgress, Done }
```

---

## Fases de Entrega

### Fase 1 — Fundação (Setup)
- [ ] Criar projeto Blazor WebAssembly
- [ ] Configurar estrutura de pastas
- [ ] Criar models (Project, TaskItem, enums)
- [ ] Criar `storage.js` com funções get/set/remove
- [ ] Criar `LocalStorageService` com JS Interop
- [ ] Registrar serviços em `Program.cs`

### Fase 2 — Dashboard e Projetos
- [ ] Criar `ProjectCard.razor`
- [ ] Criar `Dashboard.razor` com listagem de projetos
- [ ] Criar `ProjectForm.razor` (criar e editar)
- [ ] Implementar `ProjectService` (CRUD de projetos)
- [ ] Conectar persistência no `ProjectService`

### Fase 3 — Tarefas
- [ ] Criar `TaskCard.razor`
- [ ] Criar `TaskForm.razor` (modal)
- [ ] Criar `ProjectDetail.razor` com listagem de tarefas
- [ ] Implementar CRUD de tarefas no `ProjectService`
- [ ] Toggle de status concluída com um clique
- [ ] Ordenação de tarefas

### Fase 4 — Polimento Visual
- [ ] Estilizar `app.css` (paleta, tipografia, cards, badges)
- [ ] `PriorityBadge.razor` e `StatusBadge.razor`
- [ ] `ConfirmDialog.razor` (modal reutilizável)
- [ ] Indicadores visuais: prazo vencido, tarefa concluída
- [ ] % de conclusão no card de projeto
- [ ] Responsividade básica

---

## Convenções de Roteamento

```razor
@page "/"
@page "/projeto/novo"
@page "/projeto/{Id:guid}"
@page "/projeto/{Id:guid}/editar"
```

---

## Fluxo de Dados

```
Página / Componente
      ↓ chama
ProjectService (lógica de negócio)
      ↓ chama
LocalStorageService (persistência)
      ↓ usa
JS Interop → localStorage do browser
```
