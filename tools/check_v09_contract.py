from pathlib import Path
import re
root=Path(__file__).resolve().parents[1];s=root/'Assets/Scripts';art=root/'Assets/Resources/Art'
f=lambda n:(s/(n+'.cs')).read_text()
# source-contract tests: verify relationships, not Unity execution
assert 'room==1&&(level==4||level==6||level==7||level==8||level==9)' in f('DungeonDesign')
assert 'BossReady=>ExplorationCleared&&ChestOpened&&LitCount>=Seals.Count' in f('DungeonRoom')
assert 'Enemies.FindAll(e=>e&&!e.IsBoss)' in f('DungeonRoom')
assert 'arena=end-18f' in f('DungeonFactory') and 'end-5.2f' in f('DungeonFactory')
assert 'PlatformEffector2D' in f('DungeonFactory') and 'DungeonSealReward' in f('DungeonFactory')
assert 'ArrowPending||LockedByPuzzle' in f('DungeonSeal') and 'crate!=PuzzleCrate' in f('DungeonSeal')
assert 'chargeTime/.85f' in f('DungeonRun.V09') and 'chargedStrike' in f('DungeonRun.Arsenal')
assert 'WeaponAim' in f('Player') and 'V09Grip' in f('Player')
assert 'DungeonFxPool' in f('DungeonRun.V09') and 'created>=160' in f('DungeonFxPool')
assert 'DungeonKeys' in f('Player') and 'BindingMenu' in f('DungeonRun.V09')
assert 'V09Ambient' in f('DemoAudio')
for k in ('Sword','Staff','Bow','Spear','Saber','Axe'):assert (art/('V09Grip'+k+'.png')).is_file()
for k in 'Crypt Moss Crystal Ember Ice Storm Temple Blood Void Royal'.split():assert (art/('V09BG'+k+'.png')).is_file() and (art/('V09Mid'+k+'.png')).is_file()
# static formula for route size, no actual geometry collision test
counts=[(1,2),(2,2),(2,3),(2,3),(2,4),(3,3),(4,3),(4,4),(4,5),(5,5)]
for i,(a,b) in enumerate(counts):
 cw=18 if i<2 else 25 if i<6 else 30;cell=9 if i<2 else 10 if i<6 else 11;boss=18 if i in [4,6,7,8,9] else 0
 w=2*(cw+2)+(a+b)*cell+boss
 print(f'Chapter {i+1:02}: {a+b} seals, combined room widths {w} units, boss arena {bool(boss)}')
assert sum(a+b for a,b in counts)==63
print('PASS: source contracts and arithmetic. NOT a compile, runtime or solution test.')
