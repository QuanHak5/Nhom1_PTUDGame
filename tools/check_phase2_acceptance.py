from pathlib import Path
from PIL import Image, ImageChops
import csv,hashlib,collections,math,re
p=Path(__file__).resolve().parents[1];a=p/'Assets/Resources/Art';s=p/'Assets/Scripts';d=p/'docs'
rows=[]
for name in ['PHASE2_CHARACTER_ASSETS.csv','PHASE2_SPELL_ASSETS.csv']:rows+=list(csv.DictReader((d/name).open()))
assert len(rows)==619 and len({r['name'] for r in rows})==619
for r in rows:
 f=p/r['path'];assert f.is_file() and f.with_suffix('.png.meta').is_file();assert hashlib.sha256(f.read_bytes()).hexdigest()==r['sha256']
 with Image.open(f) as im:assert im.mode=='RGBA' and im.size==(int(r['width']),int(r['height'])) and im.getchannel('A').getextrema()==(0,255)
anchors=list(csv.DictReader((d/'PHASE2_POSE_ANCHORS.csv').open()));assert len(anchors)==285 and len({r['pose'] for r in anchors})==285
pose=(s/'Phase2PoseLibrary.cs').read_text()
for r in anchors:
 k=r['pose'];assert (a/f'P2Hero{k}.png').is_file() and (a/f'P2Cape{k}.png').is_file() and f'"{k}"' in pose
 for x,y in [('front_x','front_y'),('support_x','support_y')]:
  xx=float(r[x]);yy=float(r[y]);assert 0<=xx<112 and 0<=yy<112
  assert math.hypot((xx-56)*1.62/112,(56-yy)*1.56/112)<(1.1 if k.startswith("Death") else .8)
pairs={hashlib.sha256((a/f'P2Hero{r["pose"]}.png').read_bytes()+(a/f'P2Cape{r["pose"]}.png').read_bytes()).hexdigest() for r in anchors}
print('PASS: 619 RGBA PNGs, 285 pose pairs,',len(pairs),'unique body+cape payloads; component layers intentionally reuse endpoints; metadata and SHA256 match.')
for w in ['Sword','Staff','Bow','Spear','Saber','Axe']:
 base=Image.open(a/(('AscGripBow' if w=='Bow' else 'V09Grip'+w)+'.png')).convert('RGBA')
 for e in ['Flame','Frost','Storm']:
  im=Image.open(a/f'P2Material{w}{e}.png');assert im.getchannel('A').tobytes()==base.getchannel('A').tobytes();delta=ImageChops.difference(im.convert('RGB'),base.convert('RGB')).getbbox();assert delta and delta[0]>=65
print('PASS: 18 material variants keep alpha silhouette unchanged, modify tip / blade / bow limb region.')
pl=(s/'Player.cs').read_text();run=(s/'DungeonRun.cs').read_text();ars=(s/'DungeonRun.Arsenal.cs').read_text();new=(s/'DungeonRun.Phase2.cs').read_text();bolt=(s/'DungeonHeroBolt.cs').read_text();enemy=(s/'DungeonEnemy.cs').read_text();asc=(s/'DungeonRun.Ascension.cs').read_text()
for tok in ['P2Hero','P2Cape','P2RigUpper','P16Material','supportForearm','GripLocal(dir,pose,extension)','Phase2AttackKey(4)','Phase2AttackFrame','BPA.ReduceFlash']:assert tok in pl,tok
for tok in ['Phase2ElementShop','TickElementZones(dt)','elementZones.Clear()','phase2ElementRanks','CancelWeaponAction()']:assert tok in run,tok
for tok in ['elementRanks=PlayerPrefs.GetInt','PlayerPrefs.SetInt(Save+"phase2ElementRanks"','Phase2GroundSlam','Phase2ResolveLegacyAim','WeaponMuzzle(aim,true)']:assert tok in ars,tok
for tok in ['specialAction','heavyAction','elementRank=rank','ElementAreaAfterHit','enemy.HP<before']:assert tok in bolt,tok
for tok in ['freezeRecovery','FlameSplash','CombatKnockback','rank>=3','!IsBoss']:assert tok in enemy,tok
assert 'ElementRank(e),special,heavy' in asc and 'rank>=3?2:1' in asc and 'elementZones.Count>=8' in new and 'rank<4' in new
print('PASS: runtime source hooks for shared anchors, charge/special pose, two-arm rig, rank persistence, optional shop, capped zones, projectile rank snapshot, shield-aware impacts and bounded enemy movement.')
def cycle(p,multi):
 if not multi:return p
 start,peak,end=(0,.30,.39) if p<.39 else (.39,.48,.57) if p<.57 else (.57,.66,1)
 return .5*(p-start)/(peak-start) if p<=peak else .5+.5*(p-peak)/(end-peak)
assert all(int(cycle(p,True)*8)==4 for p in [.30,.48,.66]);assert int(cycle(.50,False)*8)==4
for bits in range(64):
 for e in range(1,4):
  shift=(e-1)*2;rank=1+((bits>>shift)&3)
  if rank<4:
   after=(bits&~(3<<shift))|(rank<<shift);assert ((after>>shift)&3)+1==rank+1;assert (after&~(3<<shift))==(bits&~(3<<shift))
print('PASS: numeric active-frame mapping and all 64 packed rank states (Python model, not executed C#).')
print('NOT RUN: Unity import/compile, editor QA menu, combat physics, 72 combat cases, 48 directional cases, 10-map playthrough, FPS, Windows executable, concept parity.')
