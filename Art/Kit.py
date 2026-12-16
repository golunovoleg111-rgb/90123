# blender -b -t 2 -P Kit.py
import bpy,math,random,struct,os
from mathutils import Vector
from math import sin,cos,pi
base=os.path.dirname(os.path.abspath(__file__))
bpy.ops.wm.read_factory_settings(use_empty=True)
mats={}
def mat(c):
 if c not in mats:
  m=bpy.data.materials.new(c);m.diffuse_color=[(v/255)**2.2 for v in bytes.fromhex(c)]+[1];mats[c]=m
 return mats[c]
verts=[];faces=[];colors=[]
def poly(v,c):
 faces.append(tuple(range(len(verts),len(verts)+len(v))));verts.extend(v);colors.append(c)
def rings(l,c,n=14):
 rows=[]
 for x,y,z,u,v in l:
  rows.append([(x+u*cos(2*pi*i/n+pi/n),y+v*sin(2*pi*i/n+pi/n),z) for i in range(n)])
 poly(rows[0][::-1],c);poly(rows[-1],c)
 for a,b in zip(rows,rows[1:]):
  for i in range(n):poly([a[i-1],a[i],b[i],b[i-1]],c)
def box(x,y,z,w,d,h,c):
 rings([(x,y,z+t*h/2,w*.707107,d*.707107) for t in [-1,1]],c,4)
def end(name,x,y):
 m=bpy.data.meshes.new(name);m.from_pydata(verts,[],faces);m.update()
 pal=list(dict.fromkeys(colors))
 for c in pal:m.materials.append(mat(c))
 for f,c in zip(m.polygons,colors):f.material_index=pal.index(c)
 ob=bpy.data.objects.new(name,m);bpy.context.collection.objects.link(ob);ob.location=(x,y,0)
 verts.clear();faces.clear();colors.clear()
coat='aa4433';black='24272a';chrome='a5ada6';glass='354850';skin='b28164'
for van in range(2):
 col='d1cab1' if van else coat
 rings([(0,0,.29,.88,2.2),(0,0,.42,.98,2.31),(0,0,.79,.99,2.29),(0,0,.94,.94,2.22)],col,20)
 box(0,1.67,.931,1.64,.96,.027,col)
 for side in (-1,1):
  for line in [-1.57,-.33,1.02]:box(.964*side,line,.65,.023,.016,.48,'473733')
  for j in range(10):
   box(.969*side,-.92+j*.14,.38+.018*(j%3),.015,.082,.042,'694436')
  box(.62*side,-.38,1.604+van*.45,.042,2.36,.06,black)
  box(.73*side,2.27,.53,.18,.045,.085,'d8b27f')
  if van:
   box(.948*side,-1.03,1.39,.026,.55,.152,'a94435')
   box(.948*side,-1.03,1.39,.029,.155,.53,'a94435')
   box(.46*side,.44,2.074,.34,.23,.145,'466490')
 for j in range(3):box(0,-1.53+1.12*j,1.61+van*.45,1.32,.07,.057,black)
 rings([(0,-.25,.92,1.00,1.87),(0,-.37,1.49+van*.45,.84,1.36)],glass,8)
 box(0,-.39,1.52+van*.45,1.52,2.52,.09,col)
 if van:box(0,-1.03,1.35,1.88,2.4,1.24,col)
 for s in (-1,1):
  box(0,2.25*s,.41,1.99,.09,.16,black)
  box(s*.655,2.27,.77,.45,.04,.2,'ffe0a6');box(s*.73,-2.27,.75,.32,.04,.24,'b33b26')
  box(s*1.03,.86,1.12,.26,.12,.15,col)
  box(s*.91,-.22,1.18,.09,.12,.55,col)
  box(s*.965,0,.45,.04,4.18,.08,black)
  for t in (-1,1):
   box(s*.965,t*.69,.82,.025,.22,.04,chrome)
   for rad,c,off in [(.355,black,.89),(.19,chrome,1.02),(.08,black,1.04)]:
    start=len(verts);rings([(0,0,z,rad,rad) for z in [-.11,.11]],c,28)
    verts[start:]=[(z+s*off,y+t*1.41,x+.36) for x,y,z in verts[start:]]
    for i in range(-30,0):faces[i]=faces[i][::-1]
   for j in range(6):
    box(1.158*s,1.41*t+.122*cos(j*pi/3),.36+.122*sin(j*pi/3),.012,.041,.041,black)
 for i in range(4):box(0,2.27,.68+.045*i,.75,.06,.025,black)
 box(0,-2.277,.68,.51,.04,.14,'e9dda9')
 end('Ambulance' if van else 'Wagon',van*4,0)
rings([(0,0,.79,.19,.14),(0,0,1.06,.175,.14),(0,0,1.39,.26,.17),(0,0,1.48,.16,.13)],coat)
box(0,0,.88,.39,.29,.075,'443931')
rings([(0,0,1.43,.17,.155),(0,0,1.54,.135,.13)],'68604e')
rings([(0,.02,1.51,.085,.09),(0,.02,1.63,.118,.123),(0,0,1.76,.115,.112),(0,0,1.8,.07,.07)],skin,20)
rings([(0,-.02,1.69,.13,.124),(0,-.01,1.78,.125,.129),(0,0,1.83,.08,.08)],'382a21')
box(0,.137,1.62,.037,.04,.054,skin)
for s in (-1,1):
 box(.051*s,.128,1.66,.033,.019,.016,black)
 box(s*.145,0,1.325,.046,.36,.25,'534738')
box(0,-.2,1.18,.34,.19,.46,'574f3c');box(0,-.31,1.12,.26,.075,.19,'786951')
for z in [1.08,1.33]:box(0,-.308,z,.326,.03,.028,black)
# seams, pockets, fasteners, collar, ears
box(0,.176,1.165,.019,.02,.535,'37332e')
for side in [-1,1]:
 box(.118*side,.02,1.623,.027,.049,.072,skin)
 box(.053*side,.129,1.684,.057,.013,.012,'503729')
 box(.11*side,.159,1.238,.11,.029,.094,coat)
 box(.11*side,.183,1.269,.116,.017,.024,'594939')
 box(.144*side,-.308,1.23,.032,.028,.28,'38362e')
 box(.11*side,.147,1.004,.126,.024,.021,'49392d')
box(0,.135,1.574,.069,.011,.011,'764335')
box(0,.162,.883,.079,.023,.052,'958463')
for z in [1.01,1.155,1.31]:
 box(0,.19,z,.018,.012,.017,'b5a494')
end('Walker',7,0)
rings([(0,0,0,.10,.118),(0,.03,-.39,.084,.093),(0,0,-.78,.071,.074)],'394142')
box(0,.04,-.873,.164,.282,.028,'242528')
box(0,.07,-.41,.145,.05,.126,'343739')
box(0,.047,-.813,.16,.271,.134,'312e2b');end('Leg',8,0)
rings([(0,0,0,.076,.085),(0,0,-.28,.071,.075),(0,.09,-.53,.056,.055)],coat)
rings([(0,.086,-.48,.065,.069),(0,.095,-.534,.06,.062)],'453d34')
box(0,.108,-.58,.092,.11,.14,skin);end('Arm',9,0)
for k in range(4):
 r=random.Random(44+k)
 rings([(0,0,0,.24,.23),(.18,0,3,.145,.16),(-.17,0,6,.06,.05)],'54463c',11)
 for j in range(8):
  a=j*2.39
  rings([(.56*cos(a),.56*sin(a),-.13,.094,.1),(0,0,.66,.097,.085)],'4c3a2a',6)
 for j in range(11):
  a=j*2.39;u=cos(a);v=sin(a);h=3.3+j*.42
  rings([(0,0,h-1,.105,.1),(u*1.85,v*1.85,h+.4,.04,.04)],'493e34',6)
  if k==3:continue
  c=['586339','74713d','974924'][k] if j%2 else ['404d34','5d622f','743925'][k]
  for t in range(2):
   d=r.uniform(.5,2.25);w=r.uniform(1,1.85);z=h+r.random()
   rings([(d*u,d*v,z-.52,w*.36,w*.33),(d*u+.19,d*v,z,w*.69,w*.58),(d*u-.1,d*v,z+.58,w*.54,w*.47),(d*u,d*v,z+1.04,.28,.29)],c,8)
   for i in range(24):
    ang=2.4*i;rx=r.uniform(.53,.87)*w;px=d*u+rx*cos(ang);py=d*v+rx*sin(ang);pz=z+r.uniform(-.42,.97)
    size=r.uniform(.11,.33);dx=size*cos(ang);dy=size*sin(ang)
    tint=[['83904b','a19342','b65b2b'][k],c,['475533','74753f','813c23'][k]][r.randrange(3)]
    poly([(px-dx,py-dy,pz),(px-dy,py+dx,pz+.14),(px+dx,py+dy,pz-.12),(px+dy,py-dx,pz-.08)],tint)
 end('Tree'+str(k),k*7,9)
bpy.ops.wm.save_as_mainfile(filepath=os.path.join(base,'District.blend'))
exec(compile(open(os.path.join(base,'Export.py')).read(),'Export.py','exec'))
