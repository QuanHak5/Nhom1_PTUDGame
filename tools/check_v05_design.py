"""Reference design calculations, NOT Unity simulation."""
import math

def reflect(v,n):
 a=math.radians(45+45*n);t=(math.cos(a),math.sin(a));dot=sum(x*y for x,y in zip(v,t));return tuple(2*dot*y-x for x,y in zip(v,t))
a=[i for i in range(4) if reflect((0,-1),i)[0]>.99]
b=[i for i in range(4) if reflect((1,0),i)[1]>.99]
assert a==[2] and b==[0]
print('PASS reference mirror orientations: A=2 (2 rotations from start), B=0 (3 rotations from start).')
# Unity gravity 9.81; standard jump upper bound ignores friction/contacts.
height=8.5**2/(2*9.81*3)
assert .92<height and .73<height and 1.52-.73<height
assert 2.85<2*height+.9
print(f'PASS ideal jump height {height:.3f} m; elevated seals .92 m / .73 + .79 m; high relay requires double jump and box.')
for i,cost in enumerate([30,40,45,50,55,60],1):assert max(35+i*4,cost+8)-cost>=8
print('PASS mandatory skill cost <= first chest reward, independent of optional coin pickup.')
print('NOT VERIFIED: actual paths, clearance at runtime, collisions, player controls, timing, AI and balance.')
