# TASKS.md — Tarefas de Implementação

> Este arquivo é usado pelo Antigravity para executar o projeto passo a passo.
> Cada tarefa é atômica e independente. Marque com `[x]` ao concluir.

---

## FASE 1 — Fundação

### T01 — Criar projeto Blazor WebAssembly
```
Crie um novo projeto Blazor WebAssembly com .NET 8 chamado "TaskManager".
Remova os arquivos de exemplo padrão (Counter.razor, Weather.razor, WeatherForecastService.cs).
Mantenha App.razor, MainLayout.razor, NavMenu.razor e index.html limpos.
```
- [x] Concluído

---

### T02 — Criar models
```
Crie os seguintes arquivos na pasta Models/:

1. Priority.cs — enum com valores: Low, Medium, High
2. TaskStatus.cs — enum com valores: Todo, InProgress, Done
3. Project.cs — classe Project com propriedades: Id (Guid), Name (string), Description (string?), 
   Color (string, padrão "#3B82F6"), DueDate (DateTime?), CreatedAt (DateTime), Tasks (List<TaskItem>)
4. TaskItem.cs — classe TaskItem com propriedades: Id (Guid), ProjectId (Guid), Title (string), 
   Description (string?), Priority (Priority, padrão Medium), Status (TaskStatus, padrão Todo), 
   DueDate (DateTime?), CreatedAt (DateTime)

Todas as classes devem estar no namespace TaskManager.Models.
```
- [x] Concluído

---

### T03 — Criar storage.js
```
Crie o arquivo wwwroot/js/storage.js com as seguintes funções JavaScript exportadas:

- window.storageGet(key) → retorna o valor do localStorage ou null
- window.storageSet(key, value) → salva o valor no localStorage (value já é string JSON)
- window.storageRemove(key) → remove a chave do localStorage

Adicione o script no wwwroot/index.html antes do fechamento do </body>.
```
- [x] Concluído

---

### T04 — Criar LocalStorageService
```
Crie Services/IStorageService.cs com a interface:
- Task<T?> GetAsync<T>(string key)
- Task SetAsync<T>(string key, T value)
- Task RemoveAsync(string key)

Crie Services/LocalStorageService.cs implementando a interface usando IJSRuntime.
Use System.Text.Json para serializar/deserializar.
Injete a interface como Scoped em Program.cs.
```
- [x] Concluído

---

### T05 — Criar ProjectService
```
Crie Services/ProjectService.cs com os seguintes métodos públicos:

Projetos:
- Task<List<Project>> GetProjectsAsync()
- Task<Project?> GetProjectByIdAsync(Guid id)
- Task AddProjectAsync(Project project)
- Task UpdateProjectAsync(Project project)
- Task DeleteProjectAsync(Guid id)

Tarefas:
- Task AddTaskAsync(Guid projectId, TaskItem task)
- Task UpdateTaskAsync(Guid projectId, TaskItem task)
- Task DeleteTaskAsync(Guid projectId, Guid taskId)
- Task ToggleTaskDoneAsync(Guid projectId, Guid taskId)

Todos os métodos devem carregar a lista do storage, modificar e salvar de volta.
Use a chave "task_manager_projects" no localStorage.
Injete como Scoped em Program.cs.
```
- [x] Concluído

---

## FASE 2 — Dashboard e Projetos

### T06 — Criar ProjectCard.razor
```
Crie Components/ProjectCard.razor.
Parâmetros: Project Project, EventCallback OnDelete, EventCallback OnEdit.

Exiba:
- Barra colorida lateral com a cor do projeto (Project.Color)
- Nome do projeto em destaque
- Descrição (se existir), truncada em 2 linhas
- Prazo formatado como "dd/MM/yyyy", com texto vermelho se já passou
- Barra de progresso visual com % de tarefas concluídas (Done / Total)
- Contador: "X de Y tarefas concluídas"
- Botões: Abrir, Editar, Deletar

Ao clicar em Deletar, emita o EventCallback OnDelete.
Ao clicar em Editar, emita o EventCallback OnEdit.
Ao clicar em Abrir, navegue para /projeto/{Project.Id}.
```
- [x] Concluído

---

### T07 — Criar Dashboard.razor
```
Crie Pages/Dashboard.razor com rota @page "/".

Comportamento:
- Ao inicializar, carregue a lista de projetos via ProjectService
- Exiba os ProjectCards em um grid responsivo (2 colunas em desktop, 1 em mobile)
- Exiba botão "Novo Projeto" que navega para /projeto/novo
- Se não houver projetos, exiba mensagem de estado vazio: "Nenhum projeto ainda. Crie o primeiro!"
- Ao clicar em Deletar em um card: exiba ConfirmDialog, e se confirmado, delete e recarregue a lista
- Ao clicar em Editar em um card: navegue para /projeto/{id}/editar
```
- [x] Concluído

---

### T08 — Criar ProjectForm.razor
```
Crie Pages/ProjectForm.razor com rotas:
@page "/projeto/novo"
@page "/projeto/{Id:guid}/editar"

Campos do formulário:
- Nome (input text, obrigatório, mínimo 1 caractere)
- Descrição (textarea, opcional)
- Cor (input type="color", padrão #3B82F6)
- Prazo (input type="date", opcional)

Comportamento:
- Se Id for null → modo criação: inicializa Project vazio, ao salvar chama AddProjectAsync
- Se Id tiver valor → modo edição: carrega projeto existente, ao salvar chama UpdateProjectAsync
- Após salvar, redirecione para "/"
- Botão Cancelar também redireciona para "/"
- Validação: nome não pode estar vazio
```
- [x] Concluído

---

## FASE 3 — Tarefas

### T09 — Criar PriorityBadge.razor e StatusBadge.razor
```
Crie Components/PriorityBadge.razor:
- Parâmetro: Priority Priority
- Exiba badge colorido: High=vermelho, Medium=amarelo, Low=verde
- Texto: "Alta", "Média", "Baixa"

Crie Components/StatusBadge.razor:
- Parâmetro: TaskStatus Status
- Exiba badge colorido: Todo=cinza, InProgress=azul, Done=verde
- Texto: "A Fazer", "Em Progresso", "Concluída"
```
- [x] Concluído

---

### T10 — Criar TaskCard.razor
```
Crie Components/TaskCard.razor.
Parâmetros: TaskItem Task, EventCallback OnEdit, EventCallback OnDelete, EventCallback OnToggleDone.

Exiba:
- Checkbox que ao ser clicado emite OnToggleDone
- Título: com text-decoration: line-through se Status == Done, opacidade 60%
- PriorityBadge e StatusBadge
- Prazo: se existir, formatado "dd/MM/yyyy", vermelho se vencido e não concluído
- Descrição (se existir), truncada
- Botões: Editar, Deletar
```
- [x] Concluído

---

### T11 — Criar TaskForm.razor
```
Crie Components/TaskForm.razor como componente modal.
Parâmetros: TaskItem? Task (null = criação), EventCallback<TaskItem> OnSave, EventCallback OnCancel.

Campos:
- Título (input text, obrigatório, mínimo 3 caracteres)
- Descrição (textarea, opcional)
- Prioridade (select: Alta/Média/Baixa, padrão Média)
- Status (select: A Fazer/Em Progresso/Concluída, padrão A Fazer)
- Prazo (input type="date", opcional)

Ao salvar, emita OnSave com o TaskItem preenchido.
Ao cancelar, emita OnCancel.
Exiba como overlay modal centralizado.
```
- [x] Concluído

---

### T12 — Criar ConfirmDialog.razor
```
Crie Components/ConfirmDialog.razor como modal genérico de confirmação.
Parâmetros: 
- bool IsVisible
- string Message (ex: "Tem certeza que deseja deletar este projeto?")
- EventCallback OnConfirm
- EventCallback OnCancel

Exiba overlay escurecido com caixa de diálogo centralizada.
Botões: "Confirmar" (vermelho) e "Cancelar" (neutro).
```
- [x] Concluído

---

### T13 — Criar ProjectDetail.razor
```
Crie Pages/ProjectDetail.razor com rota @page "/projeto/{Id:guid}".

Comportamento:
- Carregue o projeto pelo Id
- Exiba: nome do projeto, cor, prazo, % de conclusão
- Liste TaskCards ordenados por: prioridade (alta primeiro), depois por prazo
- Botão "Nova Tarefa" abre o TaskForm em modo criação
- Ao salvar nova tarefa: chame AddTaskAsync, feche modal, recarregue
- Ao editar: abra TaskForm com tarefa existente, ao salvar chame UpdateTaskAsync
- Ao deletar: abra ConfirmDialog, se confirmado chame DeleteTaskAsync
- Ao toggle done: chame ToggleTaskDoneAsync
- Botão "← Voltar" navega para "/"
- Se não houver tarefas: mensagem "Nenhuma tarefa ainda. Crie a primeira!"
```
- [x] Concluído

---

## FASE 4 — Polimento Visual

### T14 — Estilizar app.css
```
Estilize a aplicação em wwwroot/css/app.css com:

Paleta de cores (variáveis CSS):
- --color-bg: #0F172A (fundo escuro)
- --color-surface: #1E293B (cards)
- --color-surface-2: #334155 (inputs, hover)
- --color-primary: #3B82F6 (azul)
- --color-danger: #EF4444 (vermelho)
- --color-success: #22C55E (verde)
- --color-warning: #EAB308 (amarelo)
- --color-text: #F1F5F9 (texto principal)
- --color-text-muted: #94A3B8 (texto secundário)

Estilize:
- body com fundo --color-bg, fonte Inter ou system-ui
- .card com fundo --color-surface, border-radius 12px, sombra suave
- .btn, .btn-primary, .btn-danger, .btn-ghost
- .badge (base para PriorityBadge e StatusBadge)
- .progress-bar (barra de progresso do projeto)
- .modal-overlay e .modal-box
- .grid-projects (2 colunas, gap 24px)
- .form-group, label, input, textarea, select
- .task-done (opacidade 60%, line-through no título)
- .overdue (cor vermelha para prazos vencidos)

Responsivo: em telas < 768px, .grid-projects passa para 1 coluna.
```
- [x] Concluído

---

### T15 — Ajustar NavMenu e layout geral
```
Edite Shared/MainLayout.razor e Shared/NavMenu.razor:
- Remova links de exemplo desnecessários
- Mantenha apenas link "Dashboard" apontando para "/"
- Ajuste o layout para ocupar a tela toda sem sidebar fixa (top navbar simples)
- Adicione no topo: nome da app "TaskManager" à esquerda e link Dashboard à direita
```
- [x] Concluído

---

## CHECKLIST FINAL

- [x] Projeto compila sem erros (`dotnet build`)
- [x] Dashboard lista projetos corretamente
- [x] Criação e edição de projetos funcionam
- [x] Criação, edição, exclusão e toggle de tarefas funcionam
- [x] Dados persistem após recarregar a página (F5)
- [x] Prazos vencidos exibem alerta visual
- [x] Tarefas concluídas exibem estilo diferenciado
- [x] ConfirmDialog aparece antes de deletar
- [x] Layout responsivo funciona em tela menor
