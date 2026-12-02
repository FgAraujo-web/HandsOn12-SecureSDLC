
# HANDS-ON #12 — Desenvolvimento Seguro (SSDLC)

**Ponto de Conhecimento Tecnológico | Série #03 — Segurança Aplicacional (AppSec)**

> Explorar • Experimentar • Aprender • Partilhar

![.NET](https://img.shields.io/badge/.NET-10-512BD4)
![C%23](https://img.shields.io/badge/C%23-ASP.NET_Core-239120)
![Tests](https://img.shields.io/badge/Tests-13%2F13-success)
![Security](https://img.shields.io/badge/Security-SSDLC-blue)
![Database](https://img.shields.io/badge/Database-SQLite-003B57)

## 1. Enquadramento

Este HANDS-ON explora a aplicação prática do Secure Software Development Life Cycle (SSDLC), integrando a segurança nas diferentes fases do ciclo de desenvolvimento de software.

O projeto SecureRequest consiste numa API REST para gestão de pedidos de acesso a recursos internos de uma organização, contemplando autenticação, autorização, segregação de funções, validação de dados e auditoria.

A segurança é considerada desde a definição dos requisitos até à implementação, verificação e preparação para disponibilização da aplicação.

## 2. Objetivos

- Compreender os princípios do SSDLC.
- Definir requisitos de segurança verificáveis.
- Aplicar a metodologia STRIDE na modelação de ameaças.
- Implementar autenticação JWT e autorização baseada em perfis (RBAC).
- Garantir o controlo de acesso ao nível dos objetos.
- Aplicar a segregação de funções.
- Implementar mecanismos de auditoria.
- Gerir segredos fora do código-fonte.
- Validar os controlos através de testes manuais e automatizados.
- Analisar vulnerabilidades conhecidas nas dependências.

## 3. Tecnologias utilizadas

| Tecnologia | Finalidade |
|---|---|
| Visual Studio 2026 | Ambiente de desenvolvimento |
| .NET 10 | Plataforma aplicacional |
| C# | Linguagem de programação |
| ASP.NET Core Minimal API | Desenvolvimento da API REST |
| Entity Framework Core | Acesso e persistência de dados |
| SQLite | Base de dados local |
| JWT | Autenticação |
| RBAC | Autorização baseada em perfis |
| Serilog | Logging estruturado |
| User Secrets | Gestão local de segredos |
| xUnit | Testes automatizados |
| PowerShell | Testes manuais e configuração |
| NuGet Audit | Análise de dependências |
| STRIDE | Modelação de ameaças |

## 4. Arquitetura da solução

```mermaid
flowchart TD
    A[Cliente REST / PowerShell] --> B[API REST - ASP.NET Core]
    B --> C[Autenticação JWT]
    C --> D[Autorização RBAC]
    D --> E[Regras de negócio e segurança]
    E --> F[Entity Framework Core]
    F --> G[(SQLite)]
    E --> H[Registos de auditoria]
    H --> F
    B --> I[Serilog]
    J[User Secrets] --> C
    K[Testes xUnit] -. Validação .-> B
```

## 5. Ciclo de desenvolvimento seguro

```mermaid
flowchart LR
    A[Requisitos] --> B[Desenho seguro]
    B --> C[Implementação]
    C --> D[Verificação]
    D --> E[Disponibilização]
    E --> F[Manutenção]
    F --> A
```

O exercício abrange as fases de definição de requisitos, desenho, implementação e verificação, bem como a preparação para disponibilização.

A manutenção e a melhoria contínua são consideradas através da identificação dos riscos residuais.

## 6. Perfis de acesso

| Operação | Employee | Approver | Admin |
|---|---|---|---|
| Consultar recursos | Sim | Sim | Sim |
| Criar recursos | Não | Não | Sim |
| Criar pedidos | Sim | Sim | Não |
| Consultar pedidos próprios | Sim | Sim | Não |
| Consultar pedidos de terceiros | Não | Sim | Não |
| Aprovar ou rejeitar pedidos de terceiros | Não | Sim | Não |
| Aprovar pedidos próprios | Não | Não | Não |
| Consultar auditoria | Não | Não | Sim |

## 7. Requisitos de segurança

| ID | Requisito | Critério de aceitação |
|---|---|---|
| R01 | Autenticação JWT | Token ausente ou inválido: HTTP 401 |
| R02 | Autorização por perfil | Acesso sem permissões: HTTP 403 |
| R03 | Propriedade dos pedidos | Consulta de pedido alheio por colaborador: HTTP 404 |
| R04 | Segregação de funções | Autoaprovação impedida: HTTP 403 |
| R05 | Estado e concorrência | Segunda decisão impedida: HTTP 409 |
| R06 | Validação de dados | Motivo vazio ou superior a 500 caracteres: HTTP 400 |
| R07 | Auditoria | Criação e decisão registadas |
| R08 | Configuração segura | Login de laboratório desativado por defeito |

Documentação detalhada:

[Requisitos de segurança](docs/requirements/requisitos.md)

## 8. Modelação de ameaças — STRIDE

| Ameaça | Controlo aplicado |
|---|---|
| Spoofing | Autenticação JWT |
| Tampering | Validação de dados e controlo de estado |
| Repudiation | Registos de auditoria |
| Information Disclosure | Controlo de acesso e propriedade |
| Denial of Service | Limitação da dimensão dos campos |
| Elevation of Privilege | RBAC e segregação de funções |

A mitigação de Denial of Service é parcial. O Rate Limiting constitui uma melhoria futura.

[Consultar modelo STRIDE](docs/threat-model/stride.md)

## 9. Estrutura do repositório

```text
HandsOn12.SecureSDLC/
├── HandsOn12.Api/
├── HandsOn12.Tests/
├── docs/
│   ├── requirements/
│   │   └── requisitos.md
│   ├── threat-model/
│   │   └── stride.md
│   └── HANDS-ON_12_Manual_Tecnico_SSDLC.pdf
├── .gitignore
├── README.md
└── HandsOn12.SecureSDLC.slnx
```

## 10. Configuração e execução

### 10.1. Pré-requisitos

- .NET 10 SDK
- Visual Studio 2026
- PowerShell
- Git

### 10.2. Compilar a solução

Abrir `HandsOn12.SecureSDLC.slnx` ou executar na raiz do projeto:

```powershell
dotnet restore
dotnet build
dotnet test
```

### 10.3. Configurar a chave JWT

Gerar uma chave criptograficamente aleatória e armazená-la através do User Secrets:

```powershell
$bytes = New-Object byte[] 32
$rng = [System.Security.Cryptography.RandomNumberGenerator]::Create()
$rng.GetBytes($bytes)
$rng.Dispose()
$jwtKey = [Convert]::ToBase64String($bytes)

dotnet user-secrets set "Jwt:Key" "$jwtKey" --project .\HandsOn12.Api
```

### 10.4. Configurar os utilizadores de laboratório

```powershell
foreach ($user in @("colaborador", "colaborador2", "aprovador", "admin")) {
    $bytes = New-Object byte[] 24
    $rng = [System.Security.Cryptography.RandomNumberGenerator]::Create()
    $rng.GetBytes($bytes)
    $rng.Dispose()
    $password = [Convert]::ToBase64String($bytes)

    dotnet user-secrets set "Lab:Passwords:$user" "$password" --project .\HandsOn12.Api
}
```

As palavras-passe e a chave JWT não devem ser incluídas no código-fonte nem publicadas no GitHub.

O User Secrets destina-se exclusivamente ao desenvolvimento local e não substitui um cofre de segredos de produção.

### 10.5. Configurar HTTPS

```powershell
dotnet dev-certs https --trust
```

### 10.6. Ativar temporariamente o laboratório

```powershell
dotnet user-secrets set "Lab:EnableLogin" true --project .\HandsOn12.Api
```

Executar a API com o perfil HTTPS e o ambiente Development.

Endereço utilizado durante o exercício:

```text
https://localhost:7212
```

### 10.7. Verificar a disponibilidade da API

```powershell
$baseUrl = "https://localhost:7212"

Invoke-RestMethod -Uri "$baseUrl/api/health"
```

Resultado esperado:

```json
{
  "status": "OK"
}
```

## 11. Endpoints da API

| Método | Endpoint | Finalidade |
|---|---|---|
| GET | /api/health | Verificar disponibilidade |
| POST | /api/lab/login | Autenticação de laboratório |
| GET | /api/resources | Consultar recursos |
| POST | /api/resources | Criar recurso |
| GET | /api/requests | Consultar pedidos |
| POST | /api/requests | Criar pedido |
| GET | /api/requests/{id} | Consultar pedido |
| POST | /api/requests/{id}/decision | Aprovar ou rejeitar pedido |
| GET | /api/audit | Consultar auditoria |

Os endpoints protegidos requerem um token JWT válido e as permissões adequadas.

## 12. Resultados dos testes manuais

| ID | Cenário | Resultado | Estado |
|---|---|---|---|
| T01 | Health Check | Status OK | Aprovado |
| T02 | Acesso sem token | HTTP 401 | Aprovado |
| T03 | Autenticação JWT válida | Acesso autorizado | Aprovado |
| T04 | Token inválido | HTTP 401 | Aprovado |
| T05 | Acesso sem perfil autorizado | HTTP 403 | Aprovado |
| T06 | Criação de pedido válido | Pending | Aprovado |
| T07 | Consulta de pedido alheio | HTTP 404 | Aprovado |
| T08 | Tentativa de autoaprovação | HTTP 403 | Aprovado |
| T09 | Aprovação válida | Approved | Aprovado |
| T10 | Segunda decisão sobre pedido | HTTP 409 | Aprovado |
| T11 | Motivo vazio ou superior a 500 caracteres | HTTP 400 | Aprovado |
| T12 | Consulta de auditoria | 3 registos | Aprovado |
| T13 | Login de laboratório desativado | HTTP 404 | Aprovado |

**Resultado: 13/13 cenários de teste manual aprovados.**

## 13. Testes automatizados

Executar:

```powershell
dotnet test --verbosity normal
```

Resultados obtidos em 02/12/2026:

| Indicador | Resultado |
|---|---:|
| Testes executados | 13 |
| Testes aprovados | 13 |
| Testes falhados | 0 |
| Testes ignorados | 0 |
| Taxa de sucesso | 100% |
| Duração dos testes | 6,0 segundos |

A taxa de sucesso dos testes não corresponde à percentagem de cobertura de código.

## 14. Análise de vulnerabilidades nas dependências

```powershell
dotnet list package --vulnerable --include-transitive
```

Resultados obtidos em 02/12/2026:

| Projeto | Vulnerabilidades conhecidas identificadas |
|---|---:|
| HandsOn12.Api | 0 |
| HandsOn12.Tests | 0 |

Não foram identificadas vulnerabilidades nas dependências diretas e transitivas, considerando as fontes NuGet consultadas na data da análise.

Este resultado não constitui uma garantia de ausência de vulnerabilidades aplicacionais.

## 15. Reposição da configuração segura

Após a conclusão dos testes, desativar o login de laboratório:

```powershell
dotnet user-secrets set "Lab:EnableLogin" false --project .\HandsOn12.Api
```

Confirmar igualmente que os ficheiros `appsettings.json` e `appsettings.Development.json` mantêm:

```json
{
  "Lab": {
    "EnableLogin": false
  }
}
```

Reiniciar a aplicação.

Resultados esperados:

- POST `/api/lab/login`: HTTP 404.
- GET `/api/health`: Status OK.

A desativação do login não revoga automaticamente os tokens JWT anteriormente emitidos.

## 16. Matriz de rastreabilidade

| Requisito | Evidência | Estado |
|---|---|---|
| R01 | T02, T03, T04 | Validado |
| R02 | T05 | Validado |
| R03 | T07 | Validado |
| R04 | T08, T09 | Validado |
| R05 | T09, T10 | Parcialmente validado |
| R06 | T11 | Validado |
| R07 | T12 | Validado |
| R08 | T13 | Validado |

A validação de operações verdadeiramente simultâneas permanece por realizar.

## 17. Balanço final

| Indicador | Resultado |
|---|---|
| Testes manuais | 13/13 |
| Testes automatizados | 13/13 |
| Total de cenários e testes aprovados | 26/26 |
| Taxa de sucesso | 100% |
| Vulnerabilidades NuGet identificadas | 0 |
| Requisitos validados | 7/8 |
| Requisitos parcialmente validados | 1/8 |
| Login de laboratório | Desativado |

## 18. Manual técnico

O manual técnico apresenta o enquadramento conceptual, a arquitetura, a implementação, os controlos de segurança e as evidências recolhidas durante o exercício.

[Consultar o Manual Técnico — HANDS-ON #12 (PDF)](docs/HANDS-ON_12_Manual_Tecnico_SSDLC.pdf)

## 19. Riscos residuais e melhorias futuras

- Integração com um fornecedor de identidade de produção.
- Implementação de Rate Limiting.
- Gestão de segredos através de um cofre seguro.
- Proteção dos registos de auditoria contra adulteração.
- Testes de concorrência simultânea.
- Medição da cobertura de código.
- Gestão do ciclo de vida e revogação de tokens.
- Utilização de migrações de base de dados em produção.
- Integração de ferramentas SAST e DAST.
- Automatização das verificações de segurança em pipelines CI/CD.

O projeto destina-se exclusivamente a fins educativos e de experimentação em ambiente local. Não constitui uma solução preparada para produção.

## 20. Referências técnicas

- [OWASP Secure Software Development Lifecycle](https://owasp.org/www-project-integration-standards/)
- [OWASP SAMM](https://owaspsamm.org/)
- [OWASP Top 10](https://owasp.org/www-project-top-ten/)
- [Microsoft — Threat Modeling](https://learn.microsoft.com/en-us/azure/security/develop/threat-modeling-tool)
- [Microsoft — ASP.NET Core Security](https://learn.microsoft.com/en-us/aspnet/core/security/)
- [Microsoft — Safe storage of app secrets](https://learn.microsoft.com/en-us/aspnet/core/security/app-secrets)
- [Microsoft — NuGet Audit](https://learn.microsoft.com/en-us/nuget/concepts/auditing-packages)
- [xUnit](https://xunit.net/)

---

## Ponto de Conhecimento Tecnológico

**Série #03 — Segurança Aplicacional (AppSec)**

| HANDS-ON | Tema |
|---|---|
| #10 | Segurança de APIs REST |
| #11 | OWASP Top 10 — SQL Injection |
| #12 | Desenvolvimento Seguro — SSDLC |
| #13 | Static Application Security Testing — SAST |
| #14 | Dynamic Application Security Testing — DAST |
| #15 | Gestão de Dependências e Vulnerabilidades |
| #16 | Segurança Aplicacional — Testes Integrados |

**Explorar • Experimentar • Aprender • Partilhar**

Tecnologia na prática.
