# Task Manager (Projeto Organizador)

## 📌 O que é?
O **Task Manager** é uma aplicação Single-Page Application (SPA) de gerenciamento de tarefas feito para teste utilizando SPEC-DRIVEN-DEVELOPMENT. Ela permite aos usuários criar, organizar e acompanhar o progresso de tarefas num fluxo de trabalho visual e agradável, tudo diretamente do navegador e sem a necessidade de um servidor de banco de dados, utilizando os recursos nativos do usuário.

## 🚀 Tecnologias e Ferramentas Usadas
- **Framework:** Blazor WebAssembly (.NET 8)
- **Linguagens:** C#, HTML, CSS, JavaScript
- **Armazenamento:** LocalStorage (Persistência direta no navegador via JS Interop)
- **Estilização:** CSS puro, focado num design moderno ("Dark Theme"), responsivo, com *glassmorphism* e micro-interações.
- **Editor:** Visual Studio Code com a extensão C# Dev Kit.

## 🏗️ Especificação (SPEC) e Arquitetura

Este projeto foi reestruturado de uma arquitetura limpa (Clean Architecture com backend) para uma arquitetura ágil inteiramente client-side (Blazor WebAssembly standalone).

### Padrão Utilizado
A aplicação agora segue uma arquitetura orientada a serviços e componentes de front-end:

1. **Models (Domínio):** 
   - Arquivos como `TaskItem.cs`. 
   - Define o estado da aplicação e as entidades de dados (Id, Título, Descrição, Status, Subtarefas, Prazo).
   
2. **Services (Infraestrutura/Lógica):** 
   - Inversão de Controle com a interface `IStorageService`.
   - Implementação `LocalStorageService` que injeta o `IJSRuntime` para invocar funções client-side e garantir que as informações sejam gravadas no disco do próprio navegado sem necessidade de banco em nuvem.

3. **Components (UI/Apresentação Reutilizável):**
   - Criação de pequenas partes visuais independentes e fáceis de manter, como o `TaskCard.razor`, que exibe cada card do projeto e processa sua cor baseado no status e tempo.

4. **Pages (Rotas):**
   - As páginas atuam como orquestradoras (ex: `TaskBoard.razor` e `ProjectDetail.razor`).
   - Elas manipulam a lista principal de estado, recebem chamadas do usuário e invocam os Services para salvar tudo localmente.

5. **Interop JS (Ponte C# -> JavaScript):**
   - Utilização do script `wwwroot/js/storage.js` para conectar a lógica rica do .NET C# diretamente com a API DOM do `localStorage` dos navegadores modernos.

## ⚙️ Como Executar o Projeto Localmente

1. Certifique-se de ter o [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) instalado no seu computador.
2. Abra um terminal e navegue até a pasta do projeto Blazor (`TaskManager`):
   ```bash
   cd "TaskManager"
   ```
3. Restaure as dependências e inicie a aplicação com suporte a watch (recarga automática):
   ```bash
   dotnet watch run
   ```
4. O seu navegador padrão abrirá automaticamente a aplicação em uma URL local (ex: `http://localhost:5xxx`).

---
Desenvolvido via pair-programming com IA, modelando especificações focadas em rápida velocidade de prototipação e entrega de interfaces responsivas.
