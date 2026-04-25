# 🛒 ShoppingListApp

Um aplicativo de Lista de Compras moderno, rápido e com experiência de usuário focada em dispositivos móveis (Mobile-First). Construído com **.NET 10**, **Blazor Server** e **Tailwind CSS**.

---

## ✨ Funcionalidades Principais

*   **Categorização Inteligente com Aprendizado**: Sistema preditivo que auto-classifica os produtos em setores (Padaria, Açougue, Limpeza, etc). Ele mescla um dicionário estático com um algoritmo de **aprendizado pessoal** que lê as últimas compras no banco de dados para adaptar-se às preferências de cada usuário.
*   **Agrupamento Visual de Categorias (Prateleiras)**: O sistema separa visualmente os itens na lista usando LINQ (`GroupBy`), mimetizando a organização física de um supermercado para economizar tempo durante as compras.
*   **Experiência Mobile-First Rigorosa**: Teclado numérico otimizado (`inputmode="decimal"`), grandes *touch targets* (>44px), e interface desenhada para toque.
*   **Design Premium (Glassmorphism)**: Interface elegante com suporte nativo a **Modo Claro** e **Modo Escuro** utilizando Tailwind CSS e persistência via `localStorage`.
*   **Paginação de Alta Performance**: Implementação robusta no Backend utilizando `.Skip()` e `.Take()` do Entity Framework Core para garantir fluidez mesmo com milhares de registros.
*   **Exclusão em Cascata (Cascade Delete)**: Ao remover uma lista, todos os itens vinculados a ela são automaticamente apagados do banco, mantendo o armazenamento limpo.

---

## 🧠 Como o Projeto Funciona (Arquitetura)

O **ShoppingListApp** utiliza o modelo **Blazor Server**, o que significa que toda a lógica pesada da aplicação, renderização de interface e regras de negócio rodam diretamente no servidor.

1. **Interatividade em Tempo Real (SignalR)**: A interface no navegador do seu celular é extremamente leve. Sempre que você realiza uma ação — como marcar um item como "comprado" ou adicionar um produto —, essa ação é enviada ao servidor através de uma conexão persistente (*WebSockets*). O servidor processa o dado, atualiza o banco e devolve para o celular **apenas** o fragmento da tela que mudou (ex: o novo valor total e o *check* verde), resultando em interações instantâneas.
2. **Ciclo de Vida e Estados**: O coração da aplicação é o arquivo `Home.razor`. Ele gerencia inteligentemente duas "Visualizações" (Views):
   - *Timeline View*: Exibe o histórico de listas usando paginação assíncrona (`.Skip().Take()`).
   - *Items View*: Carrega os itens da lista selecionada de forma instantânea.
3. **Inteligência Preditiva**: O `CategoryService` funciona como motor de regra hardcoded, mas o verdadeiro brilho ocorre no `ShoppingService`, que atua como memória. O evento `@onfocusout` no frontend dispara requisições silenciosas para tentar adivinhar a categoria assim que o usuário termina de digitar o produto, populando um *Dropdown* de correção mútua.
4. **Gerenciamento de Dados (EF Core)**: Operações de salvar, ler ou deletar usam o provedor `SQLite` (`shopping.db`). O Entity Framework aplica Data Seeding de categorias na inicialização e impõe integridade referencial rigorosa (*Cascade Delete*).
5. **Segurança e Persistência no Docker**: A infraestrutura conta com configuração dedicada de **Data Protection** da Microsoft para persistir chaves de criptografia e *Antiforgery* no volume mapeado. Isso garante que as conexões em tempo real do Blazor Web App (SignalR) não quebrem e não invalidem as sessões ativas a cada ciclo de re-deploy do container.

---

## 🛠️ Tecnologias Utilizadas

*   **Backend & Frontend**: [C# .NET 10](https://dotnet.microsoft.com/) e [Blazor Server](https://dotnet.microsoft.com/apps/aspnet/web-apps/blazor) (SignalR integrado para atualizações em tempo real).
*   **Estilização**: [Tailwind CSS](https://tailwindcss.com/) (Carregado via CDN no desenvolvimento para agilidade).
*   **Banco de Dados**: [SQLite](https://www.sqlite.org/index.html) através do Entity Framework Core (`Microsoft.EntityFrameworkCore.Sqlite`).
*   **Ícones**: [Lucide Icons](https://lucide.dev/).
*   **Infraestrutura**: Docker (Multi-stage build compatível com arquitetura `ARM64`) e Docker Compose.

---

## 🚀 Como Executar o Projeto Localmente

### Pré-requisitos
*   [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0) instalado.

### Passo a Passo (Desenvolvimento)
1. Clone o repositório e navegue até a pasta do projeto:
   ```bash
   cd ShoppingListApp
   ```
2. Restaure as dependências e rode a aplicação:
   ```bash
   dotnet run
   ```
   *O Entity Framework está configurado para criar automaticamente o banco de dados (`shoppinglist.db`) e aplicar as tabelas necessárias logo na inicialização!*
3. Acesse no navegador:
   ```text
   http://localhost:5101
   ```

---

## 🐳 Como Rodar com Docker

O projeto possui um `Dockerfile` otimizado (Multi-stage build) que evita problemas clássicos de proxy e rotas estáticas no .NET 10, além de um `docker-compose.yml` que garante a persistência segura do SQLite e das chaves web.

### 1. Configuração do Ambiente
Existe um template de ambiente no projeto (`.env.example`). Copie-o para configurar suas variáveis (esta etapa garante que configurações privadas jamais cheguem ao repositório público):
```bash
cp .env.example .env
```

### 2. Subindo o Container
Basta construir e inicializar em modo *daemon* (background):
```bash
docker-compose up -d --build
```
A aplicação estará brilhando e disponível na porta `5001`!

---

## 📦 Deploy (VPS Linux / ARM64)

Foi disponibilizado um script de automação (`deploy.sh`) para atualizar a aplicação em servidores remotos de forma simplificada:

1. Modifique o script `deploy.sh` com o IP ou alias do seu servidor:
   ```bash
   REMOTE="seu_usuario@seu_ip"
   ```
2. Conceda permissão de execução:
   ```bash
   chmod +x deploy.sh
   ```
3. Execute o script para compilar e fazer o deploy seguro via `rsync`:
   ```bash
   ./deploy.sh
   ```

---

## 📂 Estrutura de Diretórios
*   `/Components/Pages/Home.razor`: O coração da UI, contendo o fluxo de Timeline, cadastro, exclusão e a mágica UI de agrupamento por Setores (Prateleiras).
*   `/Components/App.razor`: Integração com o `Tailwind CSS`, script interativo e injeção do framework core do Blazor Web App (com suporte correto a SSR StaticAssets).
*   `/Services/`: Regras de negócio, motor de machine learning simples (memória de categorias) no `CategoryService` e injeções de repositórios.
*   `/Models/`: Entidades de Domínio (`Category`, `ShoppingList`, `ShoppingItem`).
*   `/Data/`: Contexto do banco `SQLite` com Seed Data inicial e mapeamentos EF Core.
*   `/.env.example` e `/.gitignore`: Templates maduros para segregar segurança de secrets em deploys de produção.

---

**Desenvolvido com 💙 usando Blazor & Tailwind.**
