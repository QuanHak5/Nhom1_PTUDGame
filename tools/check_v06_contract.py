"""Source/asset contract only; no Unity runtime claims."""
from pathlib import Path
import re
r=Path(__file__).resolve().parents[1]; s=r/'Assets/Scripts'
run=(s/'DungeonRun.cs').read_text(); arsenal=(s/'DungeonRun.Arsenal.cs').read_text(); player=(s/'Player.cs').read_text(); combat=(s/'DungeonRun.CombatV06.cs').read_text(); bolt=(s/'DungeonHeroBolt.cs').read_text(); weapon=(s/'DungeonWeapons.cs').read_text()
for key in 'J K Y L P T R'.split(): assert f'KeyCode.{key})' in run,key
for key in 'Q F C Tab'.split(): assert f'KeyCode.{key})' not in run,key
assert 'dungeon?KeyCode.U:KeyCode.E' in player and 'DashTapWindow=.30f' in player and 'KeyCode.UpArrow' in player
assert 'roomNow.Cleared' in run and 'PuzzleInteract()' in run and 'BeginWeaponAttack(false)' in run
assert 'ManaCost={24,36,30,28,32,40}' in weapon and 'SpellMana={20,24,26}' in combat and 'MaxMana=100' in combat
assert 'if(special&&!SpendMana' in arsenal and 'SpendMana(SpellMana[element-1])' in run and run.index('if(nearest.Charge(element))')<run.index('SpendMana(SpellMana[element-1])')
assert 'candidates.Sort' in bolt and 't>=wall' in bolt and 'hit.Add(enemy)' in bolt and 'ClearAttackLine' in bolt
assert 'strikePending=false;attackQueued=false;AttackPose=0' in arsenal and 'GroundSlam' in arsenal and 'Thrust' in arsenal
assert 'PriceButton' in combat and 'DCoin' in combat and 'DShop' in arsenal
assert 'BPA.Dungeon.v06.' in run
print('PASS: source contracts for input, J, mana, weapon-specific paths, wall ordering, equip cancellation, shop and save namespace.')
print('NOT RUN: actual Unity input, collision, rendering, audio, mana state or playtest.')
