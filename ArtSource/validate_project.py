"""Static archive checks, not a Unity compiler or runtime test."""
from pathlib import Path
import json,re,hashlib
root=Path(__file__).resolve().parents[1]
scripts=list(root.glob('Assets/**/*.cs'));assert len(scripts)==12
# Strip C# comments and string/character literals, then check brackets.
lexer=re.compile(r'//[^\n]*|/\*[\s\S]*?\*/|@"(?:[^"]|"")*"|"(?:[^"\\]|\\.)*"|\'(?:[^\'\\]|\\.)*\'')
for p in scripts:
 code=lexer.sub('',p.read_text())
 stack=[]
 for c in code:
  if c in '([{':stack.append(c)
  if c in ')]}':
   assert stack and '([{'.index(stack.pop())==')]}'.index(c),(str(p),c)
 assert not stack,p
 assert p.with_suffix('.cs.meta').exists(),p
bs=(root/'Assets/DalaRunner/Scripts/SceneBootstrap.cs.meta').read_text().split('guid: ')[1].splitlines()[0]
for n in ('MainMenu','Shop','Records','Game'):
 p=root/'Assets/DalaRunner/Scenes'/f'{n}.unity'
 assert bs in p.read_text()
 guid=p.with_suffix('.unity.meta').read_text().split('guid: ')[1].splitlines()[0]
 build=(root/'ProjectSettings/EditorBuildSettings.asset').read_text()
 assert str(p.relative_to(root)) in build and guid in build
assert len(list((root/'Assets/Resources/Dala/Models').glob('*.fbx')))==19
assert len(list((root/'Assets/Resources/Dala/Textures').glob('*.png')))==28
assert len(json.loads((root/'ArtSource/FBX_validation.json').read_text()))==19
json.loads((root/'Packages/manifest.json').read_text())
print(f'PASS: {len(scripts)} C# source files bracket/metadata check, scene refs, build list, 19 FBX, 28 PNGs, package JSON.')
print('Not a C# compilation or Unity runtime test.')
