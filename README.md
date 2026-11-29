# RetroGames

Loja de jogos de consoles retrô — projeto integrador do curso **Desenvolvimento Web Full Stack com IA**.

Monolito em camadas, em um monorepo: front-end React (SPA), API ASP.NET Core e banco MySQL.

| Parte | Tecnologia |
| --- | --- |
| Back-end | .NET 10, ASP.NET Core Web API (controllers), ADO.NET com MySqlConnector |
| Banco | MySQL 8 |
| Front-end | React 19 + Vite, Bootstrap 5, React Router, Axios |
| Testes | xUnit v3 + Moq |

## Estrutura do repositório

```
RetroGames/
├── database/                     queries SQL do banco
├── RetroGames.Model/             entidades e constantes
├── RetroGames.Repository/        acesso a dados com ADO.NET
├── RetroGames.Services/          regras de negócio e ServiceModels
├── RetroGames.WebApi.ApiModels/  DTOs, envelope e ResponseCodes
├── RetroGames.WebApi/            controllers, validators e configuração
├── RetroGames.WebApi.UnitTests/  testes unitários
├── retrogames.web/               front-end React (Vite)
├── RetroGames.sln
├── AGENTS.md                     regras do projeto para o assistente de IA
└── .gitignore
```

## Como rodar localmente

1. **Banco** — crie o banco uma vez (`CREATE DATABASE retrogames CHARACTER SET utf8mb4;`) e rode, nesta ordem:
   `001_criar_tabelas.sql`, `002_dados_exemplo.sql` e `009_compras.sql` (situações dos pedidos).
   Os demais arquivos da pasta `database/` são consultas e testes das aulas.
2. **Configuração** — na raiz, copie `.env.example` para `.env` e troque `SUA_SENHA` pelas suas senhas:
   a do MySQL (`ConnectionStrings__Default`) e a do administrador inicial (`AdminInicial__Senha`).
   O `.env` está no `.gitignore` e nunca vai para o GitHub. O administrador é criado na primeira subida da API.
3. **API** — `dotnet run --project RetroGames.WebApi` sobe em http://localhost:5080
   (Swagger em http://localhost:5080/swagger, só em desenvolvimento).
4. **Front-end** — `cd retrogames.web && npm install && npm run dev` abre em http://localhost:5173.
   O Vite repassa `/api` para a API (proxy): mesma origem, sem CORS.
5. **Testes** — `dotnet test` na raiz roda os testes unitários dos Services (sem banco).

## Documentação

- `docs/MODULO_COMPRAS.md` — o que o Módulo de Compras acrescentou à especificação: endpoints,
  tabelas, regras, códigos de erro e rastreabilidade (requisito → código → teste).
- `AGENTS.md` — regras do projeto para o assistente de IA.

## Como o projeto foi desenvolvido

Usei o Claude Code como assistente durante todo o desenvolvimento, seguindo as regras do `AGENTS.md`. O processo foi sempre o mesmo: eu passava o roteiro da aula, o assistente propunha o código etapa por etapa, e eu aplicava, testava e conferia na minha máquina (Swagger, site e `dotnet test`) antes de cada commit.

Aprendi com os problemas reais do caminho: instalar o MySQL e o Node no Ubuntu, descobrir que a API não subia porque o banco não existia, entender o erro `ECONNREFUSED` do proxy e resolver os conflitos do `git am`. Cada um virou um exemplo concreto dos conceitos da disciplina.
