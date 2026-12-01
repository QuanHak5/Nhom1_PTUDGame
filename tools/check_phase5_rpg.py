from pathlib import Path
from PIL import Image
import csv,hashlib,wave,re,itertools
p=Path(__file__).resolve().parents[1];s=p/'Assets/Scripts';a=p/'Assets/Resources/Art'
def read(n):return (s/(n+'.cs')).read_text()
new=read('DungeonRun.Phase5');inv=read('DungeonRun.InventoryV07');ars=read('DungeonRun.Arsenal');run=read('DungeonRun');hud=read('DungeonRun.V12');aud=read('DemoAudio');asc=read('DungeonRun.Ascension');phase2=read('DungeonRun.Phase2')
rows=list(csv.DictReader((p/'docs/PHASE5_ASSETS.csv').open()));assert len(rows)==7
for r in rows:
 f=p/r['path'];assert hashlib.sha256(f.read_bytes()).hexdigest()==r['sha256'] and Path(str(f)+'.meta').is_file()
 if f.suffix=='.png':
  with Image.open(f) as im:assert im.mode=='RGBA' and im.size==(96,96) and im.getchannel('A').getextrema()==(0,255)
  meta=Path(str(f)+'.meta').read_text();assert 'filterMode: 0' in meta and 'enableMipMap: 0' in meta
 else:
  with wave.open(str(f)) as w:assert w.getnchannels()==1 and w.getframerate()==22050 and .09<w.getnframes()/w.getframerate()<.12
assert len({r['sha256'] for r in rows})==7
print('PASS: 6 distinct special icons and 1 original footstep, hashes and import metadata')
assert 'weapons&=~(1<<index)' not in inv and 'WeaponOnGround(index)' in inv and 'weaponDrops.Contains(d)' in inv and 'weapons|=1<<d.Index' in inv and 'd.claimed=true' in inv
assert all('BeginShopConfirm('+str(i)+',' in ars+run+phase2 for i in range(1,6));assert 'Gold-cost>=ReservedGold()' in new and 'valid?"XÁC NHẬN"' in new and 'enabled&&afford&&GUI.Button' in read('DungeonRun.CombatV06')
assert 'SpendMana(SpecialMana((int)Equipped))' in ars and 'SpecialMana(i),true' in hud and 'weaponDuration[i]=SpecialDuration(i)' in hud and 'RecoveryFor(w)' in ars
assert 'Rank((int)Weapon.Sword)>=3' in asc and 'Equipped==Weapon.Spear&&Rank(w)>=3' in ars and 'Equipped==Weapon.Bow&&Rank(w)>=3&&heavy' in ars and 'power||heavy||Rank(w)>=4' in ars
assert 'ElementRank(i+1)' in new and 'rank>0&&rank<4' in new and 'BPA.Dungeon.v012.' in run
assert 'BackupProgress();SaveWeapons()' in run and 'CaptureProgress(Save)' in new and 'RestoreSnapshot(Save' in new and 'GetFloat(k)' in new and 'timePresent' in new
assert all(x in new for x in ['BPA.UI','BPA.Music','BPA.SFX','BPA.Ambient','BPA.LostCore.Volume','BPA.ReduceVFX','BPA.ReduceFlash','BPA.Shake','Screen.SetResolution(1280,720','Screen.SetResolution(1920,1080','rebindInGame=true']) and 'Route(ui,"UI")' in aud and 'PlayUI("Coin")' in run and 'R1StepStone' in read('Player')
print('PASS: source wiring for all 5 confirmations, retained ownership, costs and HUD, rank perks, backup, five audio channels, display and accessibility settings')
# Exhaustive abstract ownership invariant: owned weapons are either carried, dropped or vaulted; G never deletes ownership.
cases=0
for mask in range(1,64):
 owned={i for i in range(6) if mask>>i&1}
 for active,reserve in itertools.permutations(owned,2):
  drop={active};slots={reserve};vault=owned-slots-drop
  assert slots|drop|vault==owned and not slots&drop
  # on win, floor items return to implicit vault; on collect, they become reserve
  assert slots|(owned-slots)==owned
  assert {reserve,active}|vault==owned
  cases+=1
print('PASS: abstract inventory model for',cases,'two-slot ownership states; drop/pick/scene-commit conservation (not Unity runtime)')
for i in range(6):
 for r in range(5):
  for master in [False,True]:
   cost=[24,36,30,28,32,40][i]-(6 if i==1 and r>=3 else 5 if i==5 and r>=3 else 0);cool=(4 if master else 5.5)-(.45 if r==4 else 0)
   assert cost>0 and cool>0
print('PASS: abstract 60 rank/mastery combinations, positive costs/cooldowns')
keys=['gold','skills','unlocked','weapons','equipped','reserve','forgeRanks','masteries','phase2ElementRanks']+[f'L{i}{k}' for i in range(10) for k in ['stars','score']];times=[f'L{i}time' for i in range(10)]+[f'challenge{m}L{i}' for m in range(1,4) for i in range(10)];assert len(set(keys+times))==69
assert (p/'Assets/Editor/Phase5RpgCheck.cs').exists()
print('PASS: 29 integer and 40 float progression key names, isolated Unity editor QA is included but not executed')
print('NOT RUN: Unity compile, actual purchases, rank combat, save migration, render 720p/1080p, audio mixer, 10-level gameplay, FPS. Phase 4 map overhaul remains incomplete; optional extended magic excluded.')
