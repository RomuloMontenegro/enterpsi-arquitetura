# EnterPsi — Sistema de Gestão Clínica (Arquitetura Web Distribuída)

Aplicação web para gestão de pacientes e acompanhamento de sessões psicoterapêuticas, estruturada com separação completa entre Front-end e Back-end, arquitetura em camadas, padrão MVC, integração entre microserviços via REST e implantação distribuída em nuvem pública.

---

## Ambientes em Produção (Nuvem Pública)

| Componente | Tecnologia | Hospedagem | Endereço |
| :--- | :--- | :--- | :--- |
| **Front-end (View)** | HTML5, CSS3, JavaScript (Fetch API) | Vercel | https://enterpsi-arquitetura-enterpsi-web.vercel.app/ |
| **Back-end Principal (API)** | C# / ASP.NET Core (.NET 10) em Docker | Render (Container 1) | https://enterpsi-api.onrender.com |
| **Microserviço de Análise** | Node.js / Express | Render (Container 2) | https://enterpsi-analytics.onrender.com |

* **Health check da API C#:** `https://enterpsi-api.onrender.com/health`
* **Health check do Microserviço Node.js:** `https://enterpsi-analytics.onrender.com/health`
* **Repositório:** `https://github.com/RomuloMontenegro/enterpsi-arquitetura`

---

## Diagrama da Arquitetura

```mermaid
flowchart LR
    User["Navegador do Usuário"] --> Web["enterpsi-web<br/>Vercel (HTML / CSS / JS)"]
    Web -->|"REST / JSON + CORS"| Ctrl

    subgraph RenderAPI["enterpsi-api — Render (Docker / C# .NET 10)"]
        Ctrl["Controllers"] --> Svc["Services"]
        Svc --> Repo["Repositories"]
        Repo --> DB[("ConexaoBanco<br/>Singleton")]
    end

    subgraph RenderMicro["enterpsi-analytics — Render (Node.js / Express)"]
        Micro["POST /analisar-evolucao<br/>Cálculo de Evolução Clínica"]
    end

    Svc -->|"HTTP REST via HttpClient"| Micro
```

---

## Estilos Arquiteturais e Padrões Aplicados

* **Front-end e Back-end Separados:** O `enterpsi-web` é totalmente desacoplado do servidor e consome a API exclusivamente via requisições HTTP (`fetch`) em formato JSON, com suporte a CORS configurado no Back-end.
* **MVC (Model-View-Controller):** `Models` (`Paciente` e `Sessao`) concentram as entidades de domínio, `Controllers` (`PacienteController` e `SessaoController`) recebem e roteiam as requisições REST e o `enterpsi-web` atua como camada de visualização (View) desacoplada.
* **Arquitetura em Camadas (Layers):** Separação explícita de responsabilidades dentro da API C#:
  1. **Controllers:** Entrada HTTP, validação de payloads e códigos de status.
  2. **Services:** Regras de negócio e orquestração da comunicação com o microserviço externo.
  3. **Repositories:** Isolamento das operações de leitura e escrita sobre os dados.
  4. **Database:** Persistência em memória centralizada.
* **Microserviços:** A responsabilidade de calcular métricas de evolução clínica (total de sessões, dias desde o último atendimento, status de acompanhamento e média de caracteres das anotações) foi isolada no serviço independente `enterpsi-analytics` em Node.js, consumido pela API C# via variável de ambiente `ANALYTICS_URL`.
* **Padrões GoF e GRASP:**
  * **Singleton (GoF):** `Database/ConexaoBanco.cs` garante instância única da base em memória durante o ciclo de vida do servidor.
  * **Factory Method (GoF):** `Factories/PacienteFactory.cs` centraliza a criação de pacientes e o incremento automático de IDs.
  * **Creator (GRASP):** `Paciente.AdicionarSessao()` encapsula a instanciação de novas sessões associadas ao paciente.

---

## Estrutura do Monorepo

```text
enterpsi-arquitetura/
├── enterpsi-api/               # Back-end principal em C# ASP.NET Core (.NET 10)
│   ├── Controllers/            # Endpoints REST (Pacientes e Sessões)
│   ├── Services/               # Regras de negócio e cliente HTTP do microserviço
│   ├── Repositories/           # Acesso aos dados
│   ├── Models/                 # Entidades Paciente e Sessao
│   ├── Factories/              # Padrão Factory Method
│   ├── Database/               # Padrão Singleton (ConexaoBanco)
│   ├── Dockerfile              # Build multi-stage para deploy em container
│   └── Program.cs              # Injeção de dependência, CORS e configuração de porta
├── enterpsi-analytics/         # Microserviço auxiliar em Node.js / Express
│   ├── index.js                # Rotas /health e /analisar-evolucao
│   └── package.json
└── enterpsi-web/               # Front-end desacoplado (HTML / CSS / JS)
    ├── index.html
    ├── style.css
    └── app.js
```

---

## Endpoints Principais da API

### CRUD 1 — Pacientes

| Método | Rota | Descrição |
| :--- | :--- | :--- |
| `GET` | `/api/pacientes` | Lista todos os pacientes cadastrados |
| `GET` | `/api/pacientes/{id}` | Busca um paciente específico pelo ID |
| `POST` | `/api/pacientes` | Cadastra um novo paciente |
| `PUT` | `/api/pacientes/{id}` | Atualiza a demanda clínica do paciente |
| `DELETE` | `/api/pacientes/{id}` | Remove o paciente e suas sessões |

### CRUD 2 — Sessões Clínicas

| Método | Rota | Descrição |
| :--- | :--- | :--- |
| `GET` | `/api/pacientes/{pacienteId}/sessoes` | Lista as sessões de um paciente |
| `POST` | `/api/pacientes/{pacienteId}/sessoes` | Registra uma nova sessão |
| `PUT` | `/api/pacientes/{pacienteId}/sessoes/{sessaoId}` | Atualiza as anotações clínicas de uma sessão |
| `DELETE` | `/api/pacientes/{pacienteId}/sessoes/{sessaoId}` | Exclui uma sessão específica |

### Integração com Microserviço

| Método | Rota | Descrição |
| :--- | :--- | :--- |
| `GET` | `/api/pacientes/{id}/resumo` | Aciona o microserviço `enterpsi-analytics` via `POST /analisar-evolucao` e retorna o resumo clínico |

---

## Execução Local

1. **API Principal (porta 5000):**

```bash
cd enterpsi-api
dotnet run
```

2. **Microserviço de Análise (porta 3001):**

```bash
cd enterpsi-analytics
npm install
npm start
```

3. **Front-end:** Em `enterpsi-web/app.js`, aponte `API_URL` para `http://localhost:5000/api` e abra `enterpsi-web/index.html` no navegador.