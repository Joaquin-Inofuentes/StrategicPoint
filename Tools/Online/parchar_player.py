#!/usr/bin/env python3
"""Cambia Assembly-CSharp.dll del player de prueba (Mono) sin rearmarlo: segundos en vez de minutos. Solo sirve para cambios de codigo.
Un [RuntimeInitializeOnLoadMethod] nuevo o un cambio de escena o de prefab necesita ConstruirRedLocal. Usa el .rsp que dejo el ultimo armado."""
import glob, os, re, subprocess, sys
R = os.environ.get('SP_MAIN') or os.path.abspath(os.path.join(os.path.dirname(__file__), '..', '..')); os.chdir(R)
A = os.environ.get('SP_ARBOL', '')   # otro arbol (worktree) del que tomar los .cs; el resto sale de SP_MAIN
A = A + '/' if A else ''
D = 'Logs/redlocal/player/redlocal_Data/Managed'
rsps = [f for f in glob.glob('Library/Bee/artifacts/*.dag/Assembly-CSharp.rsp') if 'UNITY_EDITOR"' not in open(f, encoding='utf-8-sig').read() and '-define:UNITY_EDITOR\n' not in open(f, encoding='utf-8-sig').read()]
if not rsps: sys.exit('no hay .rsp de player: arma el player una vez')
rsp = max(rsps, key=os.path.getmtime)
asm = {os.path.dirname(f) for f in glob.glob(A + 'Assets/**/*.asmdef', recursive=True)} | {os.path.dirname(f) for f in glob.glob(A + 'Assets/**/*.asmref', recursive=True)}
def mia(cs):
    d = os.path.dirname(cs)
    if any(p in ('Editor',) or p.endswith('~') or p.startswith('.') for p in d[len(A):].split('/')): return False
    while d and d != '/':
        if d in asm: return False
        d = os.path.dirname(d)
    return True
sal = 'Logs/redlocal/parche'; os.makedirs(sal, exist_ok=True)
l = [x for x in open(rsp, encoding='utf-8-sig').read().splitlines() if not re.match(r'"?Assets/.*\.cs"?$', x) and not x.startswith(('-out:', '-refout:', '-analyzer:', '/additionalfile:', '-additionalfile:'))]
l += [f'-out:"{sal}/Assembly-CSharp.dll"'] + [f'"{c}"' for c in sorted(glob.glob(A + 'Assets/**/*.cs', recursive=True)) if mia(c)]
open(f'{sal}/a.rsp', 'w').write('\n'.join(l))
U = '/opt/unity/Editor/Data/DotNetSdk'
r = subprocess.run([U + '/dotnet', sorted(glob.glob(U + '/sdk/*/Roslyn/bincore/csc.dll'))[-1], '-noconfig', f'@{sal}/a.rsp'], capture_output=True, text=True)
err = [x for x in r.stdout.splitlines() if re.search(r'error [A-Z]+\d+', x)]
if r.returncode: print('\n'.join(err[:30])); sys.exit(1)
for e in ('dll', 'pdb'):
    if os.path.exists(f'{sal}/Assembly-CSharp.{e}'): os.replace(f'{sal}/Assembly-CSharp.{e}', f'{D}/Assembly-CSharp.{e}')
print('player actualizado')
