# Backup e recuperação

SQLite em WAL requer backup consistente, não copiar apenas airport.db em uso.
`bash scripts/backup.sh` executa SQLite Backup API dentro do contentor e grava em
`backups/airport-YYYYmmdd-HHMMSS.db`. O comando alternativo é
`docker compose exec -T api dotnet Airport.Api.dll --backup /backups/nome.db`.
O painel também cria backup por serviço autenticado/auditado.

Guardar cópia cifrada fora da VM e proteger `.env`, certificados e configurações
separadamente. A base inclui hashes e dados operacionais de simulação, não
passwords/chaves de dispositivo em claro. Nunca versionar bases ou backups.

Para recuperar:

```bash
bash scripts/restore.sh backups/airport-YYYYmmdd-HHMMSS.db
curl --fail http://localhost:8080/health
docker compose logs --tail=100 api
```

O script verifica integridade e FKs antes de parar serviços, cria um backup do
estado atual, para API/simulador, copia a base para o volume e remove WAL/SHM
antigos. Reinicia API/Nginx e deixa o simulador parado para o administrador rever
o estado. Reative com `docker compose --profile simulator up -d simulator`.
Se estiver a usar HTTPS, mantenha o override compose nas operações correspondentes.

Verificação manual de backup, sem alterar o ficheiro:

```bash
python3 - <<'PY'
import sqlite3
db=sqlite3.connect('file:backups/SEU_BACKUP.db?mode=ro',uri=True)
print(db.execute('PRAGMA integrity_check').fetchall())
print(db.execute('PRAGMA foreign_key_check').fetchall())
PY
```

Esperado: `[('ok',)]` e `[]`. Repor dados fictícios não substitui recuperar backup:
reset apaga os dados operacionais, conserva contas/auditoria e gera novos UUIDs.
Após reset, reprovisione chaves e IDs dos dispositivos do simulador.
