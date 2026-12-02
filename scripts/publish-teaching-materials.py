"""Publish the classroom material in a review branch based on develop.

Creates a pull request targeting develop; never updates main or CODEOWNERS.
Uses the authenticated GitHub CLI via the backlog publisher helper.
"""
from pathlib import Path
import base64
import json
import os
import runpy

ROOT = Path(__file__).resolve().parent.parent
client = runpy.run_path(str(ROOT / 'scripts/publish-teaching-backlog.py'))
api = client['api']
REPO = client['REPO']
publication_file = ROOT / 'docs/teaching/github-publication.json'
publication = json.loads(publication_file.read_text(encoding='utf-8'))
assert publication.get('publication_status') == 'published'
branch = 'docs/aula-e-backlog'

base = api('GET', f'repos/{REPO}/git/ref/heads/develop')['object']['sha']
main_before = api('GET', f'repos/{REPO}/git/ref/heads/main')['object']['sha']
owner_before = api('GET', f'repos/{REPO}/contents/.github/CODEOWNERS?ref=develop')['sha']
tree_id = api('GET', f'repos/{REPO}/git/commits/{base}')['tree']['sha']
existing = api('GET', f'repos/{REPO}/git/trees/{tree_id}?recursive=1')['tree']
assert not any(item['path'].startswith('docs/teaching/') for item in existing), 'Review existing teaching content before replacing it.'
paths = sorted((ROOT / 'docs').rglob('*.md'))
paths += sorted((ROOT / 'docs/teaching').glob('*.html'))
paths += sorted((ROOT / 'docs/teaching').glob('*.json'))
paths += [ROOT / '.github/ISSUE_TEMPLATE/student_feature.yml', ROOT / '.github/pull_request_template.md',
          ROOT / 'scripts/generate-teaching-backlog.py', ROOT / 'scripts/generate-canvas-briefing.py',
          ROOT / 'scripts/publish-teaching-backlog.py', ROOT / 'scripts/publish-teaching-materials.py',
          ROOT / 'requests/airport.http']
entries = []
for path in paths:
    relative = path.relative_to(ROOT).as_posix()
    assert relative != '.github/CODEOWNERS' and '.env' not in path.parts
    content = path.read_text(encoding='utf-8')
    internal_host = os.environ.get('AIRPORT_INTERNAL_HOST')
    if internal_host:
        assert internal_host not in content, relative
    entries.append({'path': relative, 'mode': '100644', 'type': 'blob', 'content': content})
readme_data = api('GET', f'repos/{REPO}/contents/README.md?ref=develop')
readme = base64.b64decode(readme_data['content']).decode('utf-8')
readme = readme.replace('- SQL Server', '- SQLite')
readme += '\n## Aula e trabalho das equipas\n\n'
readme += '- [Briefing da empresa](docs/teaching/BRIEFING_EMPRESA.md)\n'
readme += '- [Guião de aula de 50 minutos](docs/teaching/AULA_50_MINUTOS.md)\n'
readme += '- [HTML para o Canvas LMS](docs/teaching/BRIEFING_CANVAS.html)\n'
readme += '- [Backlog e ligações às 33 issues](docs/teaching/BACKLOG.md)\n'
readme += f'- [Quadro Kanban]({publication["project"]["board_url"]})\n'
readme += '- [Guia dos alunos para consumir a API](docs/STUDENT_GUIDE.md)\n'
entries.append({'path': 'README.md', 'mode': '100644', 'type': 'blob', 'content': readme})
tree = api('POST', f'repos/{REPO}/git/trees', {'base_tree': tree_id, 'tree': entries})
commit = api('POST', f'repos/{REPO}/git/commits', {'message': 'docs: adicionar aula de 50 minutos e backlog das equipas', 'tree': tree['sha'], 'parents': [base]})
api('POST', f'repos/{REPO}/git/refs', {'ref': 'refs/heads/' + branch, 'sha': commit['sha']})
body = '''Publica o briefing empresarial, o guião de aula de 50 minutos e o material técnico de apoio às seis equipas. Liga o backlog às 33 issues já criadas e ao quadro Kanban.

Inclui HTML para colar no Canvas LMS e templates de issue/pull request. Os critérios dos tickets definem resultados e evidências; a implementação dos algoritmos pertence aos alunos.

Validação: 33 identificadores únicos, cinco tickets por equipa, dependências sem ciclos, ligações locais verificadas e HTML com estrutura equilibrada. Conteúdo revisto contra os contratos da API. Corrige a referência antiga a SQL Server para SQLite no README.

Destino: develop. Não altera main, CODEOWNERS ou proteções. Não inclui credenciais nem endereços internos reais. Nenhuma aplicação dos alunos foi implementada.
'''
pull = api('POST', f'repos/{REPO}/pulls', {'title': 'docs: aula de arranque e backlog das seis equipas', 'head': branch, 'base': 'develop', 'body': body})
assert api('GET', f'repos/{REPO}/git/ref/heads/main')['object']['sha'] == main_before
assert api('GET', f'repos/{REPO}/contents/.github/CODEOWNERS?ref={branch}')['sha'] == owner_before
result = {'pull_request': pull['html_url'], 'branch': branch, 'commit': commit['sha'],
          'briefing': f'https://github.com/{REPO}/blob/{commit["sha"]}/docs/teaching/BRIEFING_EMPRESA.md',
          'main_unchanged': True, 'codeowners_unchanged': True, 'files': len(entries)}
(ROOT / '.runtime/github-teaching-materials-publication.json').write_text(json.dumps(result, ensure_ascii=False, indent=2) + '\n', encoding='utf-8')
print(json.dumps(result, ensure_ascii=False), flush=True)
