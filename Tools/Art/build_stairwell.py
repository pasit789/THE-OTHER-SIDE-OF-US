"""School stairwell kit. Coordinates in helpers are Unity metres (X,Y-up,Z)."""
import bpy, math, json
from pathlib import Path
from mathutils import Vector
ROOT=Path(r'D:\Blender\THE OTHER SIDE OF US')
VERSION='StairwellLowPoly_v01'
BLEND,FBX,REVIEW=[ROOT/p/VERSION for p in ('Blend','FBX','Review')]
for p in (BLEND,FBX,REVIEW): p.mkdir(parents=True,exist_ok=True)
if (BLEND/'StairwellKit.blend').exists(): raise RuntimeError('Version exists; do not overwrite')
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
def portal(width=1.5):
 for x in (-width/2-.045,width/2+.045):box('Door jamb',(x,1.23,0),(.09,2.46,.16),metal)
 box('Door lintel',(0,2.48,0),(width+.18,.10,.16),metal)
 # Open leaf extends into the enclosure alongside the right jamb; the passage remains clear.
 box('Open metal door',(width/2,1.2,-width/2),(.055,2.4,width),door,.008)
 box('Kick plate',(width/2-.033,.25,-width/2),(.012,.32,width-.10),silver)
 rod('Lever',(width/2-.09,1.08,-1.20),(width/2-.09,1.08,-1.38),.018,silver)
 for y in (.3,1.2,2.1):rod('Hinge',(width/2,y-.04,-.03),(width/2,y+.04,-.03),.025,metal)

for i in range(12):
 h=(i+1)*.18;z=i*.32+.16
 box('Concrete tread %02d'%(i+1),(0,h/2,z),(4,h,.32),concrete,.003)
 box('Anti-slip edge',(0,h+.001,z-.125),(3.88,.008,.035),metal,.001)
box('Upper landing',(0,2.01,4.84),(4.4,.3,2),concrete)
for x in (-2.15,2.15):
 box('Side plaster',(x,2.8,2.92),(.30,5.6,5.84),plaster)
 # Painted band follows the ascent with restrained vertical seams.
 for i in range(12):box('Lower wall finish',(x-math.copysign(.156,x),(.18*(i+1)+.9)/2,i*.32+.16),(.018,.18*(i+1)+.9,.32),blue,.001)
 box('Landing dado',(x-math.copysign(.156,x),2.65,4.84),(.018,.98,2),blue,.001)
 for i in (0,3,6,9,11):
  z=i*.32+.16;h=(i+1)*.18
  rod('Railing post',(math.copysign(1.8,x),h,z),(math.copysign(1.8,x),h+.9,z),.025,metal)
 rod('Handrail',(math.copysign(1.8,x),1.08,.16),(math.copysign(1.8,x),3.06,3.68),.035,metal)
 rod('Landing rail',(math.copysign(1.8,x),3.06,3.68),(math.copysign(1.8,x),3.06,5.5),.035,metal)
box('Stair ceiling',(0,5.65,2.92),(4.6,.2,6.04),plaster)
box('Entrance header',(0,4.575,0),(4.4,1.95,.2),plaster)
finish('SchoolStaircase')
# Back wall aperture is 1.5m wide, 2.4m clear; origin at landing height.
for x in (-1.51,1.51):box('Landing door wall',(x,1.7,0),(1.48,3.4,.25),plaster)
box('Landing upper wall',(0,2.96,0),(1.55,.88,.25),plaster)
for x in (-1.51,1.51):box('Landing blue base',(x,.45,-.137),(1.48,.9,.015),blue,.001)
portal();finish('StairLandingDoor')
# Roof access room: 5m wide, 4m deep, same footprint as the original greybox.
box('Rear wall',(0,1.6,-4),(5,.25 if False else 3.2,.25),plaster)
box('Right wall',(2.5,1.6,-2),(.25,3.2,4),plaster)
# West-facing window opening.
box('Window sill wall',(-2.5,.55,-2),(.25,1.1,4),plaster)
box('Window header wall',(-2.5,2.9,-2),(.25,.6,4),plaster)
for z in (-3.6,-.4):box('Window end wall',(-2.5,1.85,z),(.25,1.5,.8),plaster)
box('Opaque blue window',(-2.5,1.85,-2),(.08,1.5,2.4),glass)
for z in (-3.2,-2,-.8):box('Window mullion',(-2.65,1.85,z),(.07,1.55,.05),metal)
for y in (1.1,2.6):box('Window frame',(-2.65,y,-2),(.07,.06,2.45),metal)
for x in (-1.65,1.65):
 box('Front wall',(x,1.6,0),(1.7,3.2,.25),plaster)
 box('Front blue plinth',(x,.20,.139),(1.7,.4,.03),blue)
box('Front lintel',(0,2.85,0),(1.6,.7,.25),plaster)
for x in (-2.5,2.5):box('Side blue plinth',(x,.2,-2),(.28,.4,4),blue)
box('Rear plinth',(0,.2,-4),(5,.4,.28),blue)
box('Roof slab',(0,3.28,-2),(5.5,.20,4.5),concrete)
box('White fascia',(0,3.38,-2),(5.55,.12,4.55),plaster)
portal()
box('Door canopy',(0,2.72,.24),(1.95,.10,.72),concrete)
box('Utility light body',(-1.17,2.48,.20),(.20,.30,.16),metal)
box('Utility light glass',(-1.17,2.48,.29),(.14,.20,.03),plaster)
rod('Drainpipe',(2.22,.08,.19),(2.22,3.20,.19),.045,metal)
for y in (.4,1.8,3):box('Pipe clip',(2.22,y,.18),(.14,.035,.12),silver)
finish('RooftopAccessHouse')
scene=bpy.context.scene;scene.unit_settings.system='METRIC'
assets[0].location=xyz((-4,0,0));assets[1].location=xyz((-4,2.16,5.7));assets[2].location=xyz((3,0,4))
box('Review floor',(0,-.10,2),(200,.1,200),mat('Stair review ground',(.22,.25,.27)),0);parts.clear()
scene.render.engine='CYCLES';scene.cycles.samples=32;scene.cycles.use_denoising=True;scene.world.color=(.45,.45,.45)
for p,power,size in [((2,8,-4),1800,7),((-8,5,4),1000,5)]:
 bpy.ops.object.light_add(type='AREA',location=xyz(p));o=bpy.context.object;o.data.energy=power;o.data.size=size;o.rotation_euler=(Vector(xyz((0,1,2)))-o.location).to_track_quat('-Z','Y').to_euler()
bpy.ops.object.camera_add(location=xyz((11,9,-12)));cam=bpy.context.object
cam.rotation_euler=(Vector(xyz((0,1.8,2)))-cam.location).to_track_quat('-Z','Y').to_euler();cam.data.type='ORTHO';cam.data.ortho_scale=15;scene.camera=cam
scene.render.resolution_x=1600;scene.render.resolution_y=1100;scene.render.resolution_percentage=100
scene.render.filepath=str(REVIEW/'StairwellKit.png');scene.render.image_settings.file_format='PNG'
bpy.ops.wm.save_as_mainfile(filepath=str(BLEND/'StairwellKit.blend'));bpy.ops.render.render(write_still=True)
print('STAIRWELL_KIT_CREATED')
