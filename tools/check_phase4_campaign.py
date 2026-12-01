from pathlib import Path
from PIL import Image
import re, math, csv, hashlib, json
p=Path(__file__).resolve().parents[1];s=p/'Assets/Scripts';a=p/'Assets/Resources/Art';f=(s/'DungeonFactory.Campaign.cs').read_text();factory=(s/'DungeonFactory.cs').read_text();design=(s/'DungeonDesign.cs').read_text()
assert 'if(level==0){BuildForgottenGate(cam);return;}' in factory and 'if(level==1){BuildMossRuins(cam);return;}' in factory and 'if(level==2){BuildCrystalDungeon(cam);return;}' in factory
maps=[{'level':1,'width':34,'split':15,'next':17.4,'floor':[(0,15,0),(17.4,34,0),(7,12,1.7)],'boxes':3,'rooms':[1,2]}, {'level':2,'width':44,'split':18,'next':21.2,'floor':[(0,8,0),(8,13,0),(8,13,-1.35),(13,18,0),(21.2,44,0),(28,35,1.9)],'boxes':4,'rooms':[2,2]}]
for data,fn in zip(maps,['BuildForgottenGate','BuildMossRuins']):
 part=f.split('private void '+fn+'(Camera cam)')[1].split('private ',1)[0];boxes=[]
 for r,id,x,y,tx,ty in re.findall(r'CrystalBox\(([ab]),"(L\d+-B\d+)",Rune.Wood,new Vector2\(([^,]+),([^\)]+)\),new Vector2\(([^,]+),([^\)]+)\)\)',part):
  spawn=[float(x.rstrip('f')),float(y.rstrip('f'))];seal=[float(tx.rstrip('f')),float(ty.rstrip('f'))];boxes.append({'id':id,'room':r,'spawn':spawn,'seal':seal})
  for px,py in (spawn,seal):assert any(l+.4<px<h-.4 and abs(py-y)<.001 for l,h,y in data['floor']),(id,px,py)
  assert abs(spawn[0]-seal[0])>=1.5
  assert (spawn[0]<data['split'] and seal[0]<data['split']) if r=='a' else (spawn[0]>data['next'] and seal[0]>data['next'])
 assert len(boxes)==data['boxes'];assert len([b for b in boxes if b['room']=='a'])==data['rooms'][0];data['box_positions']=boxes
 assert len(re.findall(r'CrystalEnemy\(',part))==data['level']+1+(2 if data['level']==2 else 0)
 assert 'CrystalRelay(s1' in part
 assert len(re.findall(r'CampaignLadder\(',part))==data['level']*2
print('PASS: authored Level01/02 branches; 7 wood boxes, 7 enemies; spawn/seal positions on design surfaces; 6 climb routes')
assert 'CampaignBridge("L01-BRIDGE",split,next,s1)' in f and 'DungeonSealReward>().Setup(run,seal)' in f
assert 'locked.Setup(b,s3.PuzzleCrate)' in f and 'b.SetElevatedKey(new Vector2(32.0f,high+.62f))' in f
assert 14*.23>=3.2 and -1.35+.55>-1.9
print('PASS: bridge source wiring, cage/key linkage, theoretical dash travel 3.22m and lower floor recovery threshold (not collision test)')
graphs=[{'SPAWN':[],'SLIME_A':['SPAWN'],'RELAY':['SPAWN'],'B01':['RELAY'],'BRIDGE':['B01'],'GATE_A':['SLIME_A','B01'],'ROOM_B':['GATE_A','BRIDGE'],'SLIME_B':['ROOM_B'],'B02':['ROOM_B'],'B03':['B02'],'EXIT':['B03','SLIME_B']}, {'SPAWN':[],'SLIME_A':['SPAWN'],'LOW_RELAY':['SPAWN'],'B01':['LOW_RELAY'],'B02':['B01'],'MELEE_A_RC2':['SPAWN'],'GATE_A':['B02','SLIME_A','MELEE_A_RC2'],'ROOM_B':['GATE_A'],'GUARD':['ROOM_B'],'KEY':['GUARD'],'CAGE':['KEY'],'B03':['CAGE'],'B04':['B03'],'SLIME_B':['ROOM_B'],'MELEE_B_RC2':['ROOM_B'],'EXIT':['B04','SLIME_B','MELEE_B_RC2']}]
for data,g in zip(maps,graphs):
 def closure(blocked=()):
  done=set()
  while True:
   n=done|{k for k,v in g.items() if k not in blocked and set(v)<=done}
   if n==done:return done
   done=n
 assert closure()==set(g)
 assert all('EXIT' not in closure([x]) for x in g if x!='EXIT')
 data['dependency_design_model']=g
print('PASS: 2 explicit dependency models have complete exit closure; each mandatory node blocks exit; no gold/chest dependencies')
rows=list(csv.DictReader((p/'docs/PHASE4_ASSETS.csv').open()));assert len(rows)==10
for row in rows:
 asset=a/(row['name']+'.png');assert hashlib.sha256(asset.read_bytes()).hexdigest()==row['sha256']
 with Image.open(asset) as im:assert im.mode=='RGBA' and im.size==(int(row['width']),int(row['height']))
 m=asset.with_suffix('.png.meta').read_text();assert 'filterMode: 0' in m and 'enableMipMap: 0' in m
print('PASS: 10 PNG assets, alpha mode, SHA256, point filtering and no mipmaps')
boss=(s/'DungeonRun.CampaignBoss.cs').read_text();enemy=(s/'DungeonEnemy.cs').read_text()
assert 'lockedTarget=hero' in enemy and 'CampaignBossAttack(pos,aim,lockedTarget' in enemy and 'CampaignBossWarning(campaignWarning,pos,lockedAim,lockedTarget' in enemy and 'campaignWarning.enabled=false;room.BossPuzzle.NextPhase()' in enemy
assert 'if(hit&&hero.x>=room.StartX&&hero.x<=room.EndX&&ClearAttackLine(at,hero))Damage(DungeonDifficulty.BossStrikeDamage(Level),at.x)' in boss
assert 'view.enabled=true' in boss and 'CampaignLineLength(at,aim)' in boss
for lev in [4,6,7,8,9]:assert 'Level=='+str(lev) in boss
print('PASS: five boss pattern branches, locked target/aim, dedicated telegraph and line-of-sight damage predicate (source check)')
assert 'BPA.Dungeon.v012.' in (s/'DungeonRun.cs').read_text() and re.search(r'bundleVersion: (0\.13\.3|0\.14\.0|0\.15\.0|0\.16\.0|0\.20\.0|1\.0\.0)',(p/'ProjectSettings/ProjectSettings.asset').read_text())
(p/'docs/PHASE4_CAMPAIGN_GRAPH.json').write_text(json.dumps(maps,indent=2))
print('NOT RUN: Unity compile, physics, playthrough, boss warning render, timing, art parity, FPS, Windows build; levels 04–10 layout overhaul pending.')
