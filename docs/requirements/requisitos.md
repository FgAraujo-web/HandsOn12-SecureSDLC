# Requisitos de segurança
| ID | Requisito | Aceitação |
|---|---|---|
| R01 | JWT válido | Sem token: 401 |
| R02 | Autorização por perfil | Colaborador não consulta auditoria: 403 |
| R03 | Propriedade | Pedido alheio: 404 |
| R04 | Segregação de funções | Autoaprovação: 403 |
| R05 | Estado e concorrência | Segunda decisão: 409 |
| R06 | Validação | Motivo vazio ou superior a 500 caracteres: 400 |
| R07 | Auditoria | Criação e decisão registadas |
| R08 | Configuração segura | Login local desativado por defeito |
