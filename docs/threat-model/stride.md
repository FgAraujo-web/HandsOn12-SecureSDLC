# STRIDE — modelo inicial
| Ameaça | Mitigação | Validação prevista |
|---|---|---|
| Spoofing | JWT assinado, validade e audiência | Token inválido: 401 |
| Tampering | DTO e controlo de estado | Decisão inválida: 409 |
| Repudiation | Auditoria transacional | Consultar auditoria |
| Information disclosure | Filtragem por proprietário | Pedido alheio: 404 |
| Denial of service | Limites de campos; risco residual | Testar entradas; rate limiting por implementar |
| Elevation of privilege | Perfis e segregação | Colaborador não aprova: 403 |
Riscos residuais: login de laboratório sem limitação de tentativas, auditoria alterável por administrador da BD, ausência de gestão de identidade de produção.
