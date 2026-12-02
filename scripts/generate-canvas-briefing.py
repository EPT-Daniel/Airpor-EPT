"""Convert the repository briefing to a pasteable Canvas LMS HTML fragment.

Uses semantic headings and inline styles only. No scripts or external stylesheets.
"""
from html import escape
from pathlib import Path
import re

ROOT = Path(__file__).resolve().parent.parent
SOURCE = ROOT / 'docs/teaching/BRIEFING_EMPRESA.md'
TARGET = ROOT / 'docs/teaching/BRIEFING_CANVAS.html'


def generate():
    blocks = re.split(r'\n\s*\n', SOURCE.read_text(encoding='utf-8').strip())
    output = ['<div lang="pt-PT" style="font-family: Arial, Helvetica, sans-serif; font-size: 16px; line-height: 1.6; color: #1f2937; background-color: #ffffff;">']
    section_open = False
    team_open = False
    for block in blocks:
        text = ' '.join(line.strip() for line in block.splitlines())
        if text.startswith('# '):
            output.extend([
                '  <div style="background-color: #10283f; color: #ffffff; padding: 24px; margin-bottom: 24px;">',
                '    <p style="margin: 0 0 8px; font-size: 14px;">REUNIÃO DE ARRANQUE DO PROJETO</p>',
                f'    <h2 style="margin: 0; font-size: 28px; line-height: 1.3; color: #ffffff;">{escape(text[2:])}</h2>',
                '  </div>',
            ])
        elif text.startswith('## '):
            if team_open:
                output.append('    </div>')
                team_open = False
            if section_open:
                output.append('  </div>')
            output.extend([
                '  <div style="margin: 28px 0;">',
                f'    <h3 style="font-size: 23px; line-height: 1.35; color: #10283f; border-bottom: 2px solid #d5dee7; padding-bottom: 8px;">{escape(text[3:])}</h3>',
            ])
            section_open = True
        elif text.startswith('### '):
            if team_open:
                output.append('    </div>')
            output.extend([
                '    <div style="border: 1px solid #d5dee7; background-color: #f8fafc; padding: 20px; margin: 18px 0;">',
                f'      <h4 style="margin: 0 0 14px; font-size: 20px; line-height: 1.35; color: #10283f;">{escape(text[4:])}</h4>',
            ])
            team_open = True
        else:
            indent = '      ' if team_open else '    '
            style = 'margin: 0 0 14px;'
            if text.startswith('A autenticação de utilizadores já existe'):
                style += ' padding: 16px; background-color: #eaf3f8; border-left: 4px solid #17648b;'
            if text.startswith('Uma entrega útil permitirá'):
                text = '<strong>Entrega esperada:</strong> ' + escape(text.removeprefix('Uma entrega útil permitirá '))
            else:
                text = escape(text)
            output.append(f'{indent}<p style="{style}">{text}</p>')
    if team_open:
        output.append('    </div>')
    if section_open:
        output.append('  </div>')
    output.append('</div>')
    TARGET.write_text('\n'.join(output) + '\n', encoding='utf-8')
    print(f'Canvas fragment generated: {TARGET.relative_to(ROOT)}')


if __name__ == '__main__':
    generate()
