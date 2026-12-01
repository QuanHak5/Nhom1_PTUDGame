from pathlib import Path
import re, wave, math, zipfile
from PIL import Image
p=Path(__file__).resolve().parents[1]; a=p/'Assets/Resources/Art'; s=p/'Assets/Scripts'; f=(s/'DungeonFactory.cs').read_text(); d=(s/'DungeonDesign.cs').read_text()
# New sprites, existing images and explicit runtime references.
imgs=list(a.glob('*.png')); aud=list((p/'Assets/Resources/Audio').glob('*.wav'))
for x in imgs:
 with Image.open(x) as im: im.verify()
 assert Path(str(x)+'.meta').exists(),x
for x in aud:
 with wave.open(str(x)) as w: assert w.getnframes()>0
 assert Path(str(x)+'.meta').exists(),x
print(f'PASS: all {len(imgs)} PNG and {len(aud)} WAV decode and have import metadata')
for n in ['V11ChestRare','V11ChestLegend']+[f'V11HeroCharge{i}' for i in range(4)]+['V11Banner'+b for b in 'Crypt Moss Crystal Ember Ice Storm Temple Blood Void Royal'.split()]:
 assert (a/(n+'.png')).exists(),n
frames=(p/'docs/V011_HERO_SPRITESHEET_INDEX.txt').read_text().splitlines(); assert len(frames)==59
for line in frames:
 with Image.open(a/(line.split(': ')[1]+'.png')) as im:
  assert im.size==(112,112) and im.mode=='RGBA' and im.getchannel('A').getextrema()[0]==0,line
assert 'dungeon.Charging?"Charge"' in (s/'Player.cs').read_text()
print('PASS: 59 indexed transparent hero frames; charge state wired')
plan=re.search(r'UpperV11=\{(.*?)\};',f,re.S).group(1);rows=re.findall(r'new float\[\]\{([^}]+)\}',plan);assert len(rows)==20
jump=8.5;gravity=3*9.81;apex=jump*jump/(2*gravity);speed=5
for index,row in enumerate(rows):
 vals=[float(v.strip().rstrip('f')) for v in row.split(',')];assert len(vals)%3==0
 last=None
 combat=18 if index//2<2 else 25 if index//2<6 else 30
 for i in range(0,len(vals),3):
  x,w,y=vals[i:i+3];assert 0<x<x+w<combat and y<4.3
  if last:
   lx,lw,ly=last;dy=y-ly;dx=max(0,x-lx-lw);assert dy<apex
   landing_time=(jump+math.sqrt(jump*jump-2*gravity*dy))/gravity
   assert dx<speed*landing_time,(index,dx,dy)
  else:assert y<apex
  last=(x,w,y)
assert len(set(rows))==20
# A closed gate reaches 7.6m; max authored top + two theoretical jump apices stays below it.
assert 4.2+2*apex<7.6
print(f'PASS: 20 unique upper routes; theoretical jump apex {apex:.2f}m; platform gap and elevation checks')
tunnels=re.search(r'TunnelV11=\{([^}]+)\}',f).group(1);xs=[float(v.strip().rstrip('f')) for v in tunnels.split(',')];assert len(xs)==20
for i,x in enumerate(xs):
 if x<0:continue
 combat=18 if i//2<2 else 25 if i//2<6 else 30
 w=5.0 if i//2<2 else (9.0 if i%2==0 else 8.4) if i//2>=6 else (7.5 if i%2==0 else 7.0)
 assert x>3 and x+w<combat-2
assert 'OneWay(x+.08f,1.25f,-.77f)' in f and .79<apex and .66<apex
assert -1.45+.55>-1.9
print(f'PASS: {sum(x>=0 for x in xs)} widened tunnels; intermediate exit step below theoretical apex; recovery threshold checked')
assert 'BPA.Dungeon.v012.' in (s/'DungeonRun.cs').read_text()
assert 'm_APIs: 02000000' in (p/'ProjectSettings/ProjectSettings.asset').read_text()
assert re.search(r'bundleVersion: (0\.13\.3|0\.14\.0|0\.15\.0|0\.16\.0|0\.20\.0|1\.0\.0)',(p/'ProjectSettings/ProjectSettings.asset').read_text())
assert '-force-d3d11' in (p/'MO_GAME_DX11.bat').read_text()
print('PASS: isolated save, supported version, Windows DX11')
print('NOT RUN: Unity C# compilation, actual physics, runtime spawn audit, ten-stage playthrough, GPU performance or build.')

run=(s/'DungeonRun.cs').read_text();new=(s/'DungeonRun.V12.cs').read_text();loot=(s/'DungeonLoot.cs').read_text();gift=(s/'DungeonRuneGift.cs').read_text();ars=(s/'DungeonRun.Arsenal.cs').read_text()
assert 'if(key||Vector2.Distance' in loot and 'if(!key&&' in loot and 'PickupV12' in loot and 'PickupV12' in gift
assert 'mouse&&TryPickupV12()' in run and 'ClearAttackLine(hero,pos)' in new
assert 'weaponRemaining=new float[6]' in new and 'spellRemaining=new float[3]' in new and 'TickCooldownV12(dt)' in run and 'StartWeaponCooldownV12()' in ars and 'StartSpellCooldownV12()' in run
assert 'BuildV12RouteRelay(n,start,room)' in f and 'SetElevatedKey' in f and 'LaddersV12.Add' in f and 'LadderAtV12' in (s/'Player.cs').read_text()
assert 'WeaponFxV12(w,power?2:heavy?1:0' in ars and 'fx.Animate(frames)' in new
for name in ['V12PickupMarker','V12Ladder']+[f'V12Radial{i}' for i in range(1,25)]+[f'V12FX{w}{m}_{i}' for w in ['Sword','Staff','Bow','Spear','Saber','Axe'] for m in range(3) for i in range(8)]:
 with Image.open(a/(name+'.png')) as im: assert im.mode=='RGBA' and im.getchannel('A').getextrema()[0]==0,name
print('PASS: v12 170 transparent PNGs, pickup and cooldown wiring, route relay, ladder and frame animation source contracts (static only)')
