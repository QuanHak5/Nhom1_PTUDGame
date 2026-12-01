"""RC6 KONG: static/source model checks, NOT Unity execution.
Usage: python tools/check_kong_level09_10.py original_RC6.zip (Pillow required).
"""
from pathlib import Path
import re,sys,zipfile,hashlib,itertools,math
from PIL import Image
root=Path(__file__).resolve().parents[1]; scripts=root/'Assets/Scripts'; art=root/'Assets/Resources/Art'
read=lambda n:(scripts/(n+'.cs')).read_text(encoding='utf-8')
allowed={'DungeonAuditRunner','DungeonBossPuzzle','DungeonEnemy','DungeonFactory.World20','DungeonRelay','DungeonRoom','DungeonRun.InventoryV07','DungeonRun','DungeonSeal'}
new={'DungeonFactory.Kong','DungeonRun.Kong','KongArenaHazard'}
with zipfile.ZipFile(sys.argv[1]) as z:
    names={n for n in z.namelist() if not n.endswith('/')}
    assert all((root/n).is_file() for n in names),'baseline file removed'
    changes={n for n in names if (root/n).read_bytes()!=z.read(n)}
    assert changes=={'Assets/Scripts/'+n+'.cs' for n in allowed}|{'HUONG_DAN_VUOT_10_AI.md'},changes
    actual={str(f.relative_to(root)) for f in (root/'Assets').rglob('*') if f.is_file()}
    assert actual-names=={'Assets/Scripts/'+n+ext for n in new for ext in ('.cs','.cs.meta')}
    assert all(n not in changes for n in names if n.endswith('.meta') or n.startswith(('Assets/Scenes/','ProjectSettings/','Packages/','Assets/Resources/','Assets/Prefabs/')))
    print('PASS 1: baseline files retained; only 9 existing C# files + walkthrough changed; 3 new C# files + meta; all existing GUIDs/scenes/assets/settings unchanged.')
    print('BASELINE: historical validate_project.py expects missing legacy DHeroPSaber1.png:', 'Assets/Resources/Art/DHeroPSaber1.png' not in names)
# GUID uniqueness and exact references for added visual content.
guids={}
for f in (root/'Assets').rglob('*.meta'):
    m=re.search(r'^guid: ([0-9a-f]{32})\s*$',f.read_text(errors='replace'),re.M);assert m and m[1] not in guids,f;guids[m[1]]=f
for f in (root/'Assets').rglob('*'):
    if f.is_file() and not f.name.endswith('.meta'):assert Path(str(f)+'.meta').is_file(),f
for n in ['DIconLight','P4StormWarning','P4StormStrike','V11ChestRare']+[f'RC2Lever{r}{state}' for r in ('Storm','Stone','Shadow','Wind','Magnet','Frost','Wood') for state in ('Off','On')]:
    with Image.open(art/(n+'.png')) as im: im.verify()
print('PASS 2:',len(guids),'unique asset GUIDs; added mechanisms reference existing valid sprites.')
# Lexical delimiter gate; not compilation. All C# files, including new files.
for f in (root/'Assets').rglob('*.cs'):
    source=re.sub(r'//[^\n]*|/\*[\s\S]*?\*/|@?"(?:\\.|[^"\\])*"|\'(?:\\.|[^\'\\])*\'', '',f.read_text(encoding='utf-8'))
    stack=[]
    for c in source:
        if c in '([{':stack.append(c)
        elif c in ')]}':assert stack and stack.pop()=='([{ '[:3][')]}'.index(c)],f
    assert not stack,f
print('PASS 3: C# lexical delimiter balance (not compiler).')
# Preserve native scene routing and enforce all gates, existing exact-element check, reset, save.
f=read('DungeonFactory.World20');assert 'if(level==8||level==9)BuildKongCircuit(room,n,start,plan.Width);' in f
assert '!(level==9&&n==0)' in f and 'CrystalBox(room,' in f and 'BuildBoss20(room,' in f
seal=read('DungeonSeal');relay=read('DungeonRelay');room=read('DungeonRoom');run=read('DungeonRun')
assert 'KongPending||RelayPending||ReactionPending||ArrowPending||LockedByPuzzle||!room.CanSeal(Number)' in seal
assert 'crate.Element!=Element || !crate.Charged' in seal and 'match.Anchor(' in seal
assert relay.index('if(!KongReady())')<relay.index('Lit=true;view.sprite=')
assert 'kongPrevious&&!kongPrevious.Lit' in relay and '!seal||!seal.Lit' in relay
assert 'BossReady=>ExplorationCleared&&LitCount>=Seals.Count' in room and 'if(!Cleared || LitCount<Seals.Count) return;' in room
assert 'foreach(var r in Rooms)all &=r.Open;' in run and 'if(all)Win();' in run
assert 'foreach(var crate in Crates)if(crate)all &= crate.Restore()' in run and 'if(!body || Sealed) return true;' in read('DungeonRuneBox')
assert 'Save="BPA.Dungeon.v012."' in run and 'RecordWin1();PlayerPrefs.Save();' in run
assert 'if(won&&Level==9&&challengeMode==0){DrawKongEnding(w,h);return;}' in run
assert 'expectedRelays=level<=1?1:level>=8?8:level>=6?3:2' in read('DungeonAuditRunner')
print('PASS 4: scoped factory, exact-element seal, mandatory relay/room/exit conditions, reset and original save path verified in source.')
# Dependency model anchored to exact factory statements. Each state = completed seals/relays;
# exploration, mirror, cage, weapon and reaction are separate inherited preconditions, assumed solvable here.
k=read('DungeonFactory.Kong')
for line in [
'KongRelay(s[2],"A • Bóng tối","Neo B02 Lửa trước",new Vector2(start+28.1f,2.5f),null,s[1])',
'KongRelay(s[4],"B • Gió","Bật A, neo B04 Từ tính",new Vector2(start+39.4f,0),a,s[3])',
'KongRelay(s[2],"A • Từ tính","Neo B01 Đá và B02 Băng",new Vector2(start+28.1f,2.3f),null,s[0],s[1])',
's[3].RequireKongSeal(s[2]);s[4].RequireKongSeal(s[2]);',
'KongRelay(s[5],"B • Gió","Bật A, neo B04 Ánh sáng và B05 Gỗ",new Vector2(start+40.0f,0),a,s[3],s[4])',
'KongRelay(s[2],"C • Băng","Neo B07 Lửa trước",new Vector2(start+29.2f,0),null,s[1])',
'KongRelay(s[4],"D • Gỗ","Bật C, neo B09 Đá",new Vector2(start+40.3f,0),a,s[3])',
'KongRelay(s[2],"C • Sét","Neo B08 Băng trước",new Vector2(start+29.2f,0),null,s[1])',
'KongRelay(s[4],"D • Bóng tối","Bật C, neo B10 Đá",new Vector2(start+40.3f,0),a,s[3])']:
    assert line in k,line
assert 's[0].ConfigureKongRelayOrder()' in k and 'previous=relay;' in seal

def model(level,n):
    count=6 if (level,n)==(10,0) else 5
    deps={f'S{i}':set() for i in range(1,count+1)}
    if (level,n)!=(10,0):
        for i in range(2,count+1):deps[f'S{i}'].add(f'S{i-1}')
    if n==0:
        for i in range(1,5):deps[f'R{i}']={f'R{i-1}'} if i>1 else set()
        deps['S1'].update(f'R{i}' for i in range(1,5))
        deps['S2'].add('S1') # existing seal lock
        deps['A']={'S2'} if level==9 else {'S1','S2'};deps['S3'].add('A')
        if level==9:deps['B']={'A','S4'};deps['S5'].add('B')
        else:
            deps['S4'].add('S3');deps['S5'].add('S3');deps['B']={'A','S4','S5'};deps['S6'].add('B')
    else:deps['C']={'S2'};deps['S3'].add('C');deps['D']={'C','S4'};deps['S5'].add('D')
    all_nodes=frozenset(deps);seen={frozenset()};todo=[frozenset()];paths={frozenset():()};rejected=0
    while todo:
        state=todo.pop()
        choices=[x for x in all_nodes-state if deps[x]<=state];rejected+=len(all_nodes-state)-len(choices)
        assert choices or state==all_nodes,('dead end',state,deps)
        if all(f'S{i}' in state for i in range(1,count+1)):assert state==all_nodes,('bypass',state)
        for x in choices:
            next_state=state|{x}
            if next_state not in seen:seen.add(next_state);todo.append(next_state);paths[next_state]=paths[state]+(x,)
    assert all_nodes in seen and rejected>0
    print(f'PASS 5.{level}.{n+1}: {len(seen)} reachable dependency states; {rejected} invalid transitions rejected in model; solution '+ ' -> '.join(paths[all_nodes]))
for l,n in itertools.product((9,10),(0,1)):model(l,n)
# Validate relay placement on existing authored floor/deck rather than air; source coordinates local.
assert 'new Slot20(21f,2.5f,false)' in f and 'new Slot20(21f,2.3f,false)' in f
assert 21 < 28.1 < 29 and 13<14.6<18.4 and 13<16.7<18.4
assert 'CampaignDeck(name,start+13f,5.4f,height)' in k and 'CampaignLadder(name+" • dây leo",start+14.6f,0,height)' in k
assert 'KongSecret(room,s[4],start,4.4f,90' in k and 'KongSecret(room,s[4],start,4.4f,150' in k
assert 'room.ExplorationCleared && (!RequiredSeal||RequiredSeal.Lit)' in read('DungeonBonusChest')
assert 'boss.Stage!=1||!boss.Unshielded' in read('KongArenaHazard') and 'run.Damage(1,' in read('KongArenaHazard')
print('PASS 6: relay/deck coordinates and optional chest dependencies checked; hazard disabled during shield phases (not physics test).')
# Run inherited optical and boss model only, not old art hashes.
prior=(root/'tools/check_rc4.py').read_text();start=prior.index('# Optical model');end=prior.index('assert \'run.RelaysRC4.Add(this)\'')
exec(prior[start:end],globals())
print('PASS 7: inherited optical and boss circuit models executed; stage sequences unchanged.')
print('NOT RUN: Unity import/compiler, actual input, collisions, physics, reset/respawn, boss fights, ending screen, save/reload, full 01–10 regression, Windows build.')
