# CONTEXT.md — Contexto do Projeto

## O que é este projeto

**TaskManager** é um gerenciador de projetos e tarefas pessoal, construído como projeto de portfólio em **Blazor WebAssembly com C#**. O objetivo é demonstrar domínio do ecossistema .NET no frontend, sem depender de um backend.

---

## Por que Blazor WebAssembly

- O desenvolvedor trabalha primariamente com C# e quer um projeto frontend sem mudar de linguagem
- Blazor WASM roda inteiramente no navegador — sem servidor necessário
- Adequado para portfólio: demonstra capacidade de construir SPAs com .NET

---

## Decisões de Design

| Decisão | Motivo |
|---|---|
| localStorage para persistência | Sem necessidade de backend; dados ficam no browser do usuário |
| CSS puro (sem Tailwind/Bootstrap) | Controle total do visual; demonstra habilidade com CSS |
| Sem autenticação | Escopo v1 pessoal; complexidade desnecessária |
| Sem subtarefas | Mantém o escopo simples e entregável |
| System.Text.Json | Nativo do .NET, sem dependência externa |

---

## Ambiente de Desenvolvimento

- .NET 8 SDK
- IDE: qualquer (Visual Studio, Rider, VS Code com extensão C#)
- Navegador moderno (Chrome, Edge, Firefox)
- Nenhum banco de dados ou servidor externo necessário

---

## Fluxo de trabalho esperado

1. Usuário abre a aplicação → vê o Dashboard com seus projetos
2. Cria um novo projeto (nome, cor, prazo)
3. Abre o projeto e cria tarefas com prioridade e prazo
4. Marca tarefas como Em Progresso ou Concluída
5. Acompanha o progresso via barra de conclusão no card do projeto
6. Dados ficam salvos automaticamente no localStorage

---

## Estilo Visual

- Tema escuro (dark mode) como padrão
- Visual limpo e moderno, sem poluição visual
- Cores com significado semântico (vermelho = perigo/atraso, verde = sucesso, amarelo = atenção)
- Inspiração: Linear, Notion, TickTick

---

## O que a IA deve saber

- Este projeto **não tem backend** — nunca gere código de API, controller, ou Entity Framework
- O estado da aplicação vive **apenas no localStorage** via JS Interop
- Cada componente deve ser **autocontido e reutilizável**
- Priorize **legibilidade do código** sobre otimização prematura
- O projeto deve **compilar e rodar** com `dotnet run` sem configuração adicional
