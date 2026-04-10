# SPEC.md — Gerenciador de Projetos e Tarefas

## Visão Geral

Aplicação web de gerenciamento de projetos e tarefas construída com **Blazor WebAssembly** e **C#**. O usuário pode organizar seu trabalho em projetos, criar tarefas com prazos e prioridades, e acompanhar o progresso — tudo com persistência local via localStorage.

---

## Usuários

- Uso pessoal / portfólio
- Usuário único, sem autenticação
- Acesso via navegador desktop

---

## Funcionalidades Principais

### 1. Projetos

- Criar um projeto com: **nome**, **descrição** (opcional), **cor de identificação**, **data de prazo**
- Editar qualquer campo do projeto
- Deletar projeto (confirmar antes — deleta também todas as tarefas do projeto)
- Listar todos os projetos na tela inicial com: nome, cor, quantidade de tarefas, prazo, % de conclusão

### 2. Tarefas

- Criar tarefa dentro de um projeto com:
  - **Título** (obrigatório)
  - **Descrição** (opcional)
  - **Prioridade**: Alta 🔴 / Média 🟡 / Baixa 🟢
  - **Data de prazo** (date picker)
  - **Status**: A Fazer / Em Progresso / Concluída
- Editar qualquer campo da tarefa
- Deletar tarefa (com confirmação)
- Marcar tarefa como concluída com um clique (toggle)
- Ordenar tarefas por: prioridade, prazo, status, data de criação

### 3. Persistência

- Todos os dados salvos via **localStorage** do navegador
- Dados carregados automaticamente ao abrir a aplicação
- Sem backend, sem banco de dados externo

---

## Regras de Negócio

- Um projeto deve ter pelo menos um caractere no nome
- Uma tarefa deve ter título com no mínimo 3 caracteres
- Prioridade padrão ao criar tarefa: **Média**
- Status padrão ao criar tarefa: **A Fazer**
- Tarefa com status "Concluída" deve ser visualmente diferenciada (texto riscado ou opacidade reduzida)
- Projeto com prazo vencido deve exibir indicador visual de atraso
- Tarefa com prazo vencido e status diferente de "Concluída" deve exibir alerta visual

---

## Telas / Páginas

| Rota | Descrição |
|---|---|
| `/` | Dashboard — lista todos os projetos |
| `/projeto/{id}` | Detalhe do projeto — lista tarefas, permite criar/editar/deletar |
| `/projeto/novo` | Formulário para criar novo projeto |
| `/projeto/{id}/editar` | Formulário para editar projeto existente |

---

## Fora do Escopo (v1)

- Autenticação / login
- Sincronização com servidor ou nuvem
- Múltiplos usuários
- Upload de arquivos
- Notificações push
- Subtarefas
- Comentários em tarefas
