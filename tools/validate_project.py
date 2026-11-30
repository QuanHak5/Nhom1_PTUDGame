from pathlib import Path
from collections import Counter
import re, wave
from PIL import Image
root=Path(__file__).resolve().parents[1]; a=root/'Assets'; art=a/'Resources/Art'; audio=a/'Resources/Audio'
biomes='Crypt Moss Crystal Ember Ice Storm Temple Blood Void Royal'.split(); runes='Wood Stone Flame Frost Storm Wind Light Shadow Magnet'.split(); foes='Slime Skeleton Bat Mage Guardian Archer Shield'.split()
names={p+b for p in ('DBG','DTile','DEdge','DColumn','DDecor','DHazard') for b in biomes}|{p+r for p in ('DBox','DSeal','DIcon') for r in runes}|{f'DFoe{f}{i}' for f in foes for i in range(4)}|{f'DHero{p}{i}' for p,n in [('Idle',4),('Run',8),('Push',4),('Attack',4),('Cast',4)] for i in range(n)}|{'DHeroJump','DHeroCast','DHeroHurt','DHeroFall','DHeroLand','DHeroDash','DSlash','DSpellFlame','DSpellFrost','DSpellStorm','DSealLit','DGate','DArch','DOrb','DChest','DChestOpen','DPortal','DTorch','Solid'}|{f'DTorch{i}' for i in range(4)}
weapons='Sword Staff Bow Spear Saber Axe'.split()
names|={f'DHero{prefix}{w}{f}' for prefix in ['W','P'] for w in weapons for f in range(6)}|{f'DWFX{w}' for w in ['Sword','Spear','Saber','Axe']}|{f'DHeroCarry{i}' for i in range(4)}|{f'DHeroCast{e}{i}' for e in ['Flame','Frost','Storm'] for i in range(4)}|{f'DFoe{f}{st}' for f in foes for st in ['Wind','Hurt','Attack0','Attack1','Attack2']}|set('DCoin DKey DCage DMirror DReceiver DLiftMark DChain DArrow DWarning'.split())
names|={'DShop'+n for n in 'Sword Staff Bow Spear Saber Axe Dash Jump Armor Heart Focus'.split()}|{'DV06'+n for n in 'Ring Flash Arcane Fire Thunder ArrowHit FrostHit ArcaneHit FireHit ThunderHit EarthHit'.split()}
names|={f'V07Held{w}' for w in weapons}|{f'V07Mural{b}' for b in biomes}|{f'V07Barrier{b}' for b in 'Flame Frost Storm Wind Light Shadow Magnet Melt'.split()}|{f'V07DHeroIdle{i}' for i in range(4)}|{f'V07DHeroRun{i}' for i in range(8)}|{f'V07DHero{n}' for n in 'Jump Fall Land Dash Hurt'.split()}|{'V07PlateI','V07PlateII'}
names|={'V08Target','V08MenuHero','V08MenuArt','V08Mist'}|{f'V08Boss{b}{f}' for b in ['Fire','Ice','Storm','Shadow','Royal'] for f in ['0','1','2','3','Wind','Hurt','Attack0','Attack1','Attack2']}
names|={p.stem for p in art.glob("V09*.png")}|{p.stem for p in art.glob("V10*.png")}
for n in names:
 p=art/(n+'.png'); assert p.is_file() and p.with_suffix('.png.meta').is_file(), n
 with Image.open(p) as im: im.verify()
print('PASS: required PNG sprites and import metadata:',len(names))
clips='Sword Hit Hurt Coin Chest Rune Spell Dash Warn Defeat Victory Door Jump Grab'.split()+[f'DungeonMusic{i}' for i in range(5)]
clips+=['W'+w for w in weapons]+['P'+w for w in weapons]+['BossStrike','FoeSwing','FoeDeath','KeyPickup','ChestReveal','CageOpen','MirrorTurn','CastFlame','CastFrost','CastStorm']
clips+=['ImpactPower']+['V07Hit'+w for w in weapons]
clips+=['V08Menu','V08Combat','V08Boss','FoeCast']
clips+=["V09Ambient"]+[f"V10Ambient{i}" for i in range(10)]
for n in clips:
 p=audio/(n+'.wav'); assert p.is_file() and p.with_suffix('.wav.meta').is_file(),n
 with wave.open(str(p)) as f: assert f.getnframes()>0
print('PASS: required WAV clips and metadata:',len(clips))
meta={}
for p in a.rglob('*'):
 if p.is_file() and not p.name.endswith('.meta'): assert Path(str(p)+'.meta').exists(),p
 if p.is_file() and p.name.endswith('.meta'):
  m=re.search(r'^guid: ([a-f0-9]{32})\s*$',p.read_text(errors='replace'),re.M); assert m,p
  assert m.group(1) not in meta,(p,meta.get(m.group(1)));meta[m.group(1)]=p
print('PASS: unique asset GUIDs:',len(meta))
settings=(root/'ProjectSettings/EditorBuildSettings.asset').read_text(); names2=['MainMenu']+[f'Level{i:02}' for i in range(1,11)]
scene_guid=re.search(r'^guid: (\w+)',(a/'Scripts/DemoScene.cs.meta').read_text(),re.M).group(1)
for i,n in enumerate(names2,-1):
 p=a/'Scenes'/f'{n}.unity'; s=p.read_text(); assert f'levelIndex: {i}' in s and 'baked: 0' in s and scene_guid in s, n
 g=re.search(r'^guid: (\w+)',Path(str(p)+'.meta').read_text(),re.M).group(1)
 assert f'path: Assets/Scenes/{n}.unity\n    guid: {g}' in settings,n
print('PASS: scene indices and Build Settings GUIDs:',len(names2))
# Lexical delimiter test only; no compiler available.
for f in a.rglob('*.cs'):
 s=f.read_text();s=re.sub(r'//[^\n]*|/\*[\s\S]*?\*/|@?"(?:\\.|[^"\\])*"|\'(?:\\.|[^\'\\])*\'', '',s); stack=[]
 for c in s:
  if c in '([{': stack.append(c)
  elif c in ')]}': assert stack and stack.pop()=='([{ '[ ')]}'.index(c)],f
 assert not stack,f
print('PASS: lexical delimiter balance for C# files (not compilation)')
print('NOT RUN: Unity import/compile, runtime, spawn audit, playthrough, gameplay balance, Windows build.')
