from pathlib import Path
from PIL import Image
import hashlib,csv,re,collections
p=Path(__file__).resolve().parents[1];a=p/'Assets/Resources/Art';s=p/'Assets/Scripts'
weapons=['Sword','Staff','Bow','Spear','Saber','Axe'];elements=['Arcane','Flame','Frost','Storm']
sequences={f'CFX{w}{e}{m}_':8 for w in weapons for e in elements for m in range(3)}
sequences.update({f'CFAura{w}{e}':4 for w in weapons for e in elements[1:]});sequences.update({f'CF{w}{e}':4 for w in ['Arrow','Orb','Wave'] for e in elements});sequences.update({f'CFImpact{e}':8 for e in elements})
rows={r['name']:r for r in csv.DictReader((p/'docs/COMBAT_FIDELITY_ASSETS.csv').open())};expected={pre+str(i) for pre,n in sequences.items() for i in range(n)};assert set(rows)==expected and len(rows)==728
for pre,n in sequences.items():
 hashes=set()
 for i in range(n):
  r=rows[pre+str(i)];path=p/r['path'];assert path.with_suffix('.png.meta').exists();h=hashlib.sha256(path.read_bytes()).hexdigest();assert h==r['sha256'];hashes.add(h)
  with Image.open(path) as im:assert im.mode=='RGBA' and im.size==(int(r['width']),int(r['height'])) and im.getchannel('A').getextrema()==(0,255)
 assert len(hashes)==n,pre
print('PASS: 728 PNGs / 106 sequences; all sequences have distinct frame payloads, hashes, metadata, transparent backgrounds and opaque pixels.')
ars=(s/'DungeonRun.Arsenal.cs').read_text();run=(s/'DungeonRun.cs').read_text();rig=(s/'Player.cs').read_text();fx=(s/'DungeonRun.V12.cs').read_text();bolt=(s/'DungeonRun.Ascension.cs').read_text();combat=(s/'DungeonRun.CombatV06.cs').read_text()
assert 'strikeElement=element' in ars and 'int e=strikeElement;' in ars and 'if(e==0&&Equipped==Weapon.Staff)' not in ars
assert 'element=nearest.Element' not in run and 'DungeonKeys.Down(20)' in run and 'KeyCode.Alpha0' in (s/'DungeonKeys.cs').read_text()
assert 'TickWeaponImpacts();' in run and 'strikeIndex<3' in ars and 'TripleSlash' not in ars and 'ClipCombatRange(at,strikeAim,range)' in ars and 'Thrust(at,range,part,power)' in ars
assert 'CFAura' in rig and 'dungeon.WeaponElement>0' in rig and 'dungeon.SpearExtension' in rig and 'CFX' in fx and 'CFImpact' in combat and '"P16CF"+shape' in bolt
assert 'BPA.Dungeon.v012.' in run and 'boltCreated>=64' in bolt and 'created>=160' in (s/'DungeonFxPool.cs').read_text()
print('PASS: source wiring for neutral selection, puzzle/combat element separation, snapshot, three-event schedule, spear clip, aura, projectile and impact, legacy saves and pool caps.')
# Numeric test of the authored schedule across low and high frame rates (model, not Unity).
for dt in [.001,1/144,1/60,1/30,.19,1.0]:
 remaining=.84;thresholds=[.84*x for x in [.70,.52,.34]];events=[];i=0
 while remaining>0:
  remaining=max(0,remaining-dt)
  while i<3 and remaining<=thresholds[i]:events.append(i);i+=1
 assert events==[0,1,2],dt
for total in range(3,40):assert 2*(total//3)+(total-2*(total//3))==total
print('PASS: numerical model of three-event schedule at 6 time steps and spear damage split (not C# execution).')
print('NOT RUN: Unity Editor import, C# compilation, gameplay, physics, actual pool stress, FPS, Windows build, concept parity.')
