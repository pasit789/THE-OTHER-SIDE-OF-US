"""School stairwell kit. Coordinates in helpers are Unity metres (X,Y-up,Z)."""
import bpy, math, json
from pathlib import Path
from mathutils import Vector
ROOT=Path(r'D:\Blender\THE OTHER SIDE OF US')
VERSION='RooftopGardenLowPoly_v01'
BLEND,FBX,REVIEW=[ROOT/p/VERSION for p in ('Blend','FBX','Review')]
for p in (BLEND,FBX,REVIEW): p.mkdir(parents=True,exist_ok=True)
if (BLEND/'RooftopGardenKit.blend').exists(): raise RuntimeError('Version exists; do not overwrite')
bpy.ops.object.select_all(action='SELECT');bpy.ops.object.delete(use_global=False)
def mat(n,c):
 m=bpy.data.materials.new(n);m.diffuse_color=(*c,1);m.use_nodes=True
 p=next(n for n in m.node_tree.nodes if n.type=='BSDF_PRINCIPLED')
 p.inputs['Base Color'].default_value=(*c,1);p.inputs['Roughness'].default_value=.78
 return m
plaster=mat('Stair warm plaster',(.64,.63,.54))
blue=mat('Stair slate dado',(.18,.28,.30))
concrete=mat('Stair cast concrete',(.38,.40,.39))
metal=mat('Stair charcoal steel',(.08,.105,.11))
door=mat('Stair painted door',(.40,.48,.46))
glass=mat('Stair blue glazing',(.10,.23,.29))
silver=mat('Stair hardware',(.43,.45,.43))
parts=[];assets=[]
def xyz(p):return (p[0],-p[2],p[1])
def box(n,p,s,m,bevel=.004):
 bpy.ops.mesh.primitive_cube_add(size=1,location=xyz(p));o=bpy.context.object;o.name=n;o.dimensions=(s[0],s[2],s[1])
 bpy.ops.object.transform_apply(location=False,rotation=False,scale=True);o.data.materials.append(m)
 if bevel:
  b=o.modifiers.new('Soft edges','BEVEL');b.width=bevel;b.segments=1;bpy.ops.object.modifier_apply(modifier=b.name)
 parts.append(o);return o
def rod(n,a,b,r,m):
 a,b=Vector(xyz(a)),Vector(xyz(b));d=b-a
 bpy.ops.mesh.primitive_cylinder_add(vertices=8,radius=r,depth=d.length,location=(a+b)/2)
 o=bpy.context.object;o.name=n;o.rotation_euler=d.to_track_quat('Z','Y').to_euler();o.data.materials.append(m);parts.append(o)
def finish(n):
 bpy.ops.object.select_all(action='DESELECT')
 for o in parts:o.select_set(True)
 bpy.context.view_layer.objects.active=parts[0];bpy.ops.object.join();o=bpy.context.object;o.name=n
 bpy.ops.object.transform_apply(location=False,rotation=True,scale=True)
 bpy.context.scene.cursor.location=(0,0,0);bpy.ops.object.origin_set(type='ORIGIN_CURSOR')
 bpy.ops.export_scene.fbx(filepath=str(FBX/(n+'.fbx')),use_selection=True,axis_forward='-Z',axis_up='Y',bake_anim=False,object_types={'MESH'})
 parts.clear();assets.append(o);return o

wood=mat('Amber teak',(.48,.25,.095))
soil=mat('Garden earth',(.12,.075,.035))
green=mat('Garden sage',(.21,.36,.12))
lightgreen=mat('Garden olive',(.38,.49,.19))
terra=mat('Garden terracotta',(.53,.22,.105))
flower=mat('Garden ochre petals',(.82,.55,.14))
def cone(n,p,r1,r2,h,m,vertices=10):
 bpy.ops.mesh.primitive_cone_add(vertices=vertices,radius1=r1,radius2=r2,depth=h,location=xyz(p))
 o=bpy.context.object;o.name=n;o.data.materials.append(m);parts.append(o);return o
def bush(p,scale,m):
 bpy.ops.mesh.primitive_ico_sphere_add(subdivisions=1,radius=1,location=xyz(p))
 o=bpy.context.object;o.name='Faceted leaves';o.scale=scale;o.data.materials.append(m);parts.append(o)
def plant(x,z,base=.48):
 rod('Plant stem',(x,base,z),(x,base+.38,z),.015,green)
 bush((x,base+.22,z),(.27,.22,.19),green)
 bush((x+.10,base+.35,z+.04),(.18,.16,.14),lightgreen)
 for j in range(5):
  a=j*math.tau/5
  bush((x+math.cos(a)*.065,base+.49,z+math.sin(a)*.065),(.065,.065,.035),flower)
 cone('Flower centre',(x,base+.50,z),.04,.04,.025,soil,8)
# One reusable slatted bench, four instances in Unity.
for x in (-1,1):
 for z in (-.22,.22):rod('Steel bench leg',(x,.04,z),(x,.48,z),.032,metal)
 rod('Back support',(x,.3,.25),(x,1.24,.38),.028,metal)
 rod('Foot brace',(x,.18,-.22),(x,.18,.22),.025,metal)
for i in range(4):box('Rounded teak seat',(0,.49,-.25+i*.16),(2.6,.075,.135),wood,.018)
for i in range(3):
 o=box('Teak backrest',(0,.80+i*.18,.31+i*.018),(2.6,.14,.065),wood,.015)
 for x in (-1,1):rod('Bolt',(x,.80+i*.18,.265+i*.018),(x,.80+i*.18,.277+i*.018),.013,silver)
finish('GardenBench')
for x in (-3,3):
 for z in (-2.5,2.5):
  box('Post',(x,1.45,z),(.14,2.9,.14),metal)
  box('Foot plate',(x,.035,z),(.26,.07,.26),silver)
for x in (-3,3):box('Long beam',(x,2.92,0),(.18,.18,5.5),wood,.012)
for i in range(9):box('Roof slat',(0,3.05,-2.6+i*.65),(6.5,.12,.18),wood,.012)
finish('GardenPergola')
# Trough with hollow-looking soil inset and rim.
box('Trough body',(0,.22,0),(2.8,.44,.8),terra,.025)
box('Soil',(0,.448,0),(2.63,.025,.63),soil,.005)
for z in (-.37,.37):box('Trough rim',(0,.47,z),(2.86,.07,.08),terra,.01)
for x in (-1.39,1.39):box('End rim',(x,.47,0),(.08,.07,.8),terra,.01)
for i in range(5):plant(-1+i*.5,0)
finish('FlowerTrough')
cone('Tapered pot',(0,.24,0),.20,.29,.48,terra)
cone('Pot rim',(0,.47,0),.31,.31,.08,terra)
cone('Pot earth',(0,.512,0),.265,.265,.01,soil)
for x,z in ((0,0),(-.12,.04),(.1,-.08)):plant(x,z,.52)
finish('FlowerPot')
for x in (-2,2):
 rod('Fence post',(x,0,0),(x,1.6,0),.035,metal)
 cone('Post cap',(x,1.62,0),.05,.035,.04,silver)
for y in (0,1.55):rod('Frame',(-2,y,0),(2,y,0),.025,metal)
# Diamond lattice clipped to panel frame.
for slope in (-1,1):
 for k in range(-16,17):
  b=k*.25
  pts=[]
  for x in (-2,2):
   y=slope*x+b
   if 0<=y<=1.55:pts.append((x,y,0))
  for y in (0,1.55):
   x=(y-b)/slope
   if -2<=x<=2:pts.append((x,y,0))
  if len(pts)>=2:rod('Diamond wire',pts[0],pts[1],.008,metal)
finish('GardenFencePanel')
# 2m floor module, shallow inset border implied by separated beveled tile edge.
box('Concrete paver',(0,-.025,0),(1.98,.05,1.98),plaster,.006)
finish('RoofPaver')
cone('Can body',(0,.24,0),.19,.22,.44,blue,12)
cone('Can top',(0,.47,0),.22,.18,.05,blue,12)
cone('Fill opening',(0,.5,0),.075,.075,.012,metal,12)
rod('Spout',( .16,.18,0),(.52,.48,0),.045,blue)
cone('Rose nozzle',(.55,.51,0),.075,.075,.05,silver,10)
for a,b in [((-.17,.12,0),(-.34,.16,0)),((-.34,.16,0),(-.34,.5,0)),((-.34,.5,0),(-.16,.5,0))]:rod('Handle',a,b,.025,blue)
finish('WateringCan')
box('Bin',(0,.46,0),(.65,.92,.65),blue,.035)
box('Lid',(0,.94,0),(.71,.08,.71),metal,.02)
box('Opening',(0,.985,0),(.34,.012,.22),metal)
for x in (-.25,.25):rod('Bin foot',(x,.02,0),(x,.08,0),.035,metal)
finish('RooftopBin')
box('Vent housing',(0,.6,0),(1.7,1.2,1.3),blue,.025)
box('Vent cap',(0,1.24,0),(1.85,.1,1.45),metal,.015)
for i in range(5):box('Louver',( .865,.3+i*.17,0),(.055,.075,1.1),silver,.005)
finish('RooftopVent')
for x in (-.35,.35):rod('Ladder rail',(x,0,0),(x,2.5,0),.027,metal)
for i in range(8):rod('Ladder rung',(-.35,.15+i*.3,0),(.35,.15+i*.3,0),.023,silver)
finish('TankLadder')
# Review arrangement only; exports have zero-ground origins.
for i,o in enumerate(assets):o.location=xyz(((i%4)*4,0,(i//4)*6))
scene=bpy.context.scene;scene.unit_settings.system='METRIC'
scene.render.engine='CYCLES';scene.cycles.samples=24;scene.cycles.use_denoising=True
scene.world.color=(.4,.4,.4)
bpy.ops.object.light_add(type='AREA',location=xyz((4,12,-5)))
bpy.context.object.data.energy=2500;bpy.context.object.data.size=10
bpy.ops.object.camera_add(location=xyz((18,16,-18)))
cam=bpy.context.object;cam.rotation_euler=(Vector(xyz((5,1,5)))-cam.location).to_track_quat('-Z','Y').to_euler()
cam.data.type='ORTHO';cam.data.ortho_scale=25;scene.camera=cam
scene.render.resolution_x=1600;scene.render.resolution_y=1000;scene.render.resolution_percentage=100
scene.render.filepath=str(REVIEW/'RooftopGardenKit.png')
bpy.ops.wm.save_as_mainfile(filepath=str(BLEND/'RooftopGardenKit.blend'))
bpy.ops.render.render(write_still=True)
print('ROOFTOP_GARDEN_CREATED',len(assets))
