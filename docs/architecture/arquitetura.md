# Arquitetura
```mermaid
flowchart LR
 U[Cliente HTTPS] --> A[API REST / JWT]
 A --> R[Regras de negócio]
 R --> D[(SQLite / EF Core)]
 R --> L[Auditoria na base de dados]
 A --> S[Serilog consola]
```
Fronteiras de confiança: cliente/API e API/persistência. Segredos fora do repositório. SQLite local; EnsureCreated para laboratório.
