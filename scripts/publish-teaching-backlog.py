"""Publish the prepared teaching backlog using an authenticated GitHub CLI.

Reuses existing issues by stable title, records confirmed results after each
write and leaves repository branches, protections and CODEOWNERS unchanged.
"""
from pathlib import Path
import json
import os
import shutil
import subprocess
import time

ROOT = Path(__file__).resolve().parent.parent
FOLDER = ROOT / 'docs/teaching'
REPO = 'EPT-Daniel/Airpor-EPT'
OWNER = REPO.split('/')[0]
GH = os.environ.get('GH_BIN') or shutil.which('gh') or str(ROOT / '.runtime/github-cli/bin/gh.exe')
STATE = FOLDER / 'github-publication.json'
MANIFEST = json.loads((FOLDER / 'tickets.json').read_text(encoding='utf-8'))
state = json.loads(STATE.read_text(encoding='utf-8')) if STATE.exists() else {'repository': REPO, 'issues': {}}


def save():
    temporary = STATE.with_suffix('.tmp')
    temporary.write_text(json.dumps(state, ensure_ascii=False, indent=2) + '\n', encoding='utf-8')
    temporary.replace(STATE)


def api(method, endpoint, data=None):
    command = [GH, 'api', '--method', method, endpoint,
               '-H', 'Accept: application/vnd.github+json', '-H', 'X-GitHub-Api-Version: 2022-11-28']
    if data is not None:
        command += ['--input', '-']
    result = subprocess.run(command, input=json.dumps(data, ensure_ascii=False) if data is not None else None,
                            capture_output=True, text=True, encoding='utf-8')
    if result.returncode:
        raise RuntimeError(f'{method} {endpoint}: {result.stderr.strip()} {result.stdout[:500]}')
    if method != 'GET':
        time.sleep(.8)
    return json.loads(result.stdout) if result.stdout.strip() else None


def gql(query, variables=None):
    result = api('POST', 'graphql', {'query': query, 'variables': variables or {}})
    if result.get('errors'):
        raise RuntimeError(json.dumps(result['errors'], ensure_ascii=False))
    return result['data']


def pages(endpoint):
    result = []
    page = 1
    while True:
        separator = '&' if '?' in endpoint else '?'
        items = api('GET', f'{endpoint}{separator}per_page=100&page={page}')
        result.extend(items)
        if len(items) < 100:
            return result
        page += 1


def publish_issues():
    repo = api('GET', f'repos/{REPO}')
    assert repo['has_issues'] and repo['permissions']['push']
    remote = [issue for issue in pages(f'repos/{REPO}/issues?state=all') if 'pull_request' not in issue]
    for ticket in MANIFEST['tickets']:
        matches = [issue for issue in remote if issue['title'].startswith(f'[{ticket["key"]}] ')]
        if len(matches) > 1:
            raise RuntimeError('Duplicate issue key: ' + ticket['key'])
        if matches:
            issue = matches[0]
            verb = 'Reused'
        else:
            body = (FOLDER / ticket['file']).read_text(encoding='utf-8').split('\n', 1)[1].strip()
            body = f'<!-- airport-ept-ticket:{ticket["key"]} -->\n\n' + body
            issue = api('POST', f'repos/{REPO}/issues', {'title': ticket['title'], 'body': body})
            remote.append(issue)
            verb = 'Created'
        state['issues'][ticket['key']] = {name: issue[name] for name in ('id', 'node_id', 'number', 'html_url', 'title')}
        save()
        print(f'{verb} {ticket["key"]}: {issue["html_url"]}', flush=True)


def organize_issues():
    labels = {label['name'] for label in pages(f'repos/{REPO}/labels')}
    for name in sorted({label for ticket in MANIFEST['tickets'] for label in ticket['labels']}):
        if name in labels:
            continue
        color = '0969DA' if name.startswith('team:') else '8250DF' if name.startswith('type:') else 'D93F0B' if name.endswith('high') else '6E7781'
        api('POST', f'repos/{REPO}/labels', {'name': name, 'color': color, 'description': 'Organização do trabalho das equipas Airport EPT'})
        print('Label ready: ' + name, flush=True)
    milestones = {milestone['title']: milestone for milestone in pages(f'repos/{REPO}/milestones?state=all')}
    for title in dict.fromkeys(ticket['milestone'] for ticket in MANIFEST['tickets']):
        if title not in milestones:
            milestones[title] = api('POST', f'repos/{REPO}/milestones', {'title': title, 'description': 'Etapa de entrega; datas acordadas na reunião de trabalho.'})
    for ticket in MANIFEST['tickets']:
        issue = state['issues'][ticket['key']]
        body = (FOLDER / ticket['file']).read_text(encoding='utf-8').split('\n', 1)[1].strip()
        for key, dependency in state['issues'].items():
            body = body.replace(f'`{key}`', f'[{key} (#{dependency["number"]})]({dependency["html_url"]})')
        body = body.replace('Os identificadores do backlog não são números de issues. Depois da publicação,\nrelacionar as issues reais e as entregas dos repositórios envolvidos.',
                            'As dependências acima apontam para as issues reais. Relacionar também as entregas dos repositórios envolvidos.')
        body = f'<!-- airport-ept-ticket:{ticket["key"]} -->\n\n' + body
        api('PATCH', f'repos/{REPO}/issues/{issue["number"]}', {'body': body, 'labels': ticket['labels'], 'milestone': milestones[ticket['milestone']]['number']})
        print('Organized: ' + ticket['key'], flush=True)
    state['milestones'] = {title: {'number': milestone['number'], 'url': milestone['html_url']} for title, milestone in milestones.items() if title in {ticket['milestone'] for ticket in MANIFEST['tickets']}}
    save()


def project():
    viewer = gql('query { viewer { login id } repository(owner:"EPT-Daniel",name:"Airpor-EPT") { id projectsV2(first:100) { nodes { id title number url public closed } } } }')
    assert viewer['viewer']['login'].lower() == OWNER.lower()
    title = 'Airport EPT — Trabalho das equipas'
    candidates = [p for p in viewer['repository']['projectsV2']['nodes'] if p['title'] == title and not p['closed']]
    if state.get('project'):
        p = state['project']
    elif candidates:
        p = candidates[0]
    else:
        p = gql('mutation($input:CreateProjectV2Input!){createProjectV2(input:$input){projectV2{id title number url public}}}',
                {'input': {'ownerId': viewer['viewer']['id'], 'repositoryId': viewer['repository']['id'], 'title': title}})['createProjectV2']['projectV2']
    state['project'] = p
    save()
    gql('mutation($input:UpdateProjectV2Input!){updateProjectV2(input:$input){projectV2{id public}}}',
        {'input': {'projectId': p['id'], 'public': True, 'shortDescription': 'Backlog das seis equipas de desenvolvimento do aeroporto.',
                   'readme': 'As issues definem tarefas e critérios. Fluxo: Backlog → Pronto → Em desenvolvimento → Em revisão → Concluído. As contas dos alunos, responsáveis e datas são definidos pelo docente; não incluir credenciais no quadro.'}})
    data = gql('query($id:ID!){node(id:$id){... on ProjectV2{fields(first:100){nodes{... on ProjectV2SingleSelectField{id name options{id name color description}}}} views(first:20){nodes{id name number layout}} items(first:100){nodes{id content{... on Issue{id number}}}}}}}', {'id': p['id']})['node']
    status = next(field for field in data['fields']['nodes'] if field.get('name') == 'Status')
    names = [('Backlog', 'GRAY', 'Trabalho identificado, ainda sem início.'),
             ('Pronto', 'BLUE', 'Pode ser iniciado pela equipa responsável.'),
             ('Em desenvolvimento', 'YELLOW', 'Implementação em curso.'),
             ('Em revisão', 'PURPLE', 'Entrega apresentada para revisão.'),
             ('Concluído', 'GREEN', 'Critérios verificados e entrega aceite.')]
    aliases = {'Backlog': 'Todo', 'Em desenvolvimento': 'In Progress', 'Concluído': 'Done'}
    options = []
    kept = set()
    for name, color, description in names:
        option = {'name': name, 'color': color, 'description': description}
        existing = next((o for o in status['options'] if o['name'] in (name, aliases.get(name))), None)
        if existing:
            option['id'] = existing['id']
            kept.add(existing['id'])
        options.append(option)
    options.extend(o for o in status['options'] if o['id'] not in kept)
    gql('mutation($input:UpdateProjectV2FieldInput!){updateProjectV2Field(input:$input){projectV2Field{... on ProjectV2SingleSelectField{id name options{id name}}}}}',
        {'input': {'fieldId': status['id'], 'singleSelectOptions': options}})
    data = gql('query($id:ID!){node(id:$id){... on ProjectV2{fields(first:100){nodes{... on ProjectV2SingleSelectField{id name options{id name}}}} views(first:20){nodes{id name number layout}} items(first:100){nodes{id content{... on Issue{id number}}}}}}}', {'id': p['id']})['node']
    status = next(field for field in data['fields']['nodes'] if field.get('name') == 'Status')
    options = {option['name']: option['id'] for option in status['options']}
    views = data['views']['nodes']
    view = next((view for view in views if view['name'] == 'Kanban'), None)
    if view is None and len(views) == 1 and views[0]['name'].startswith('View'):
        view = gql('mutation($input:UpdateProjectV2ViewInput!){updateProjectV2View(input:$input){projectV2View{id name number layout}}}',
                   {'input': {'viewId': views[0]['id'], 'name': 'Kanban', 'layout': 'BOARD_LAYOUT'}})['updateProjectV2View']['projectV2View']
    if view is None:
        view = gql('mutation($input:CreateProjectV2ViewInput!){createProjectV2View(input:$input){projectV2View{id name number layout}}}',
                   {'input': {'projectId': p['id'], 'name': 'Kanban', 'layout': 'BOARD_LAYOUT'}})['createProjectV2View']['projectV2View']
    state['project']['board_url'] = p['url'] + '/views/' + str(view['number'])
    state['project']['status_field_id'] = status['id']
    save()
    existing_items = {item['content']['id']: item['id'] for item in data['items']['nodes'] if item.get('content') and item['content'].get('id')}
    for ticket in MANIFEST['tickets']:
        issue = state['issues'][ticket['key']]
        item_id = existing_items.get(issue['node_id'])
        if item_id is None:
            item_id = gql('mutation($input:AddProjectV2ItemByIdInput!){addProjectV2ItemById(input:$input){item{id}}}',
                          {'input': {'projectId': p['id'], 'contentId': issue['node_id']}})['addProjectV2ItemById']['item']['id']
        initial = 'Pronto' if ticket['key'] == 'BASE-01' else 'Backlog'
        if 'project_item_id' not in issue:
            gql('mutation($input:UpdateProjectV2ItemFieldValueInput!){updateProjectV2ItemFieldValue(input:$input){projectV2Item{id}}}',
                {'input': {'projectId': p['id'], 'itemId': item_id, 'fieldId': status['id'], 'value': {'singleSelectOptionId': options[initial]}}})
        issue['project_item_id'] = item_id
        save()
        print(f'Kanban: {ticket["key"]} ({initial})', flush=True)
    state['publication_status'] = 'published'
    save()


if __name__ == '__main__':
    publish_issues()
    organize_issues()
    project()
    print(json.dumps({'issues': len(state['issues']), 'board': state['project']['board_url']}, ensure_ascii=False), flush=True)
