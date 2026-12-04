"""Build a modular library kit in Blender 3.5; existing assets remain untouched."""
import bpy, math, random, json
from pathlib import Path
from mathutils import Vector

ROOT = Path(r'D:\Blender\THE OTHER SIDE OF US')
VERSION = 'LibraryLowPoly_v01'
BLEND, FBX, REVIEW = [ROOT / p / VERSION for p in ('Blend', 'FBX', 'Review')]
for p in (BLEND, FBX, REVIEW):
    p.mkdir(parents=True, exist_ok=True)
if (BLEND / 'LibraryKit.blend').exists():
    raise RuntimeError('Version already exists; choose a new version before rebuilding.')
bpy.ops.object.select_all(action='SELECT')
bpy.ops.object.delete(use_global=False)
with bpy.data.libraries.load(str(ROOT / 'Blend/ClassroomLowPoly_v01/TeacherDesk.blend'), link=False) as (src, dst):
    dst.materials = src.materials

def material(name, color):
    m = bpy.data.materials.get(name) or bpy.data.materials.new(name)
    m.diffuse_color = (*color, 1)
    m.use_nodes = True
    p = next(n for n in m.node_tree.nodes if n.type == 'BSDF_PRINCIPLED')
    p.inputs['Base Color'].default_value = (*color, 1)
    p.inputs['Roughness'].default_value = .75
    return m

wood = bpy.data.materials.get('Amber teak')
metal = bpy.data.materials.get('Graphite enamel')
assert wood and metal, 'Original classroom materials missing'
paper = material('Library aged paper', (.68,.61,.43))
brass = material('Library muted brass', (.42,.30,.12))
covers = [material('Library cloth '+n,c) for n,c in [
    ('oxblood',(.22,.045,.04)),('sage',(.14,.23,.16)),('navy',(.055,.12,.19)),
    ('ochre',(.40,.23,.065)),('charcoal',(.07,.08,.075))]]
parts=[]
assets=[]

def box(name, pos, size, mat, bevel=.004):
    bpy.ops.mesh.primitive_cube_add(size=1, location=pos)
    o=bpy.context.object; o.name=name; o.dimensions=size
    bpy.ops.object.transform_apply(location=False, rotation=False, scale=True)
    o.data.materials.append(mat)
    if bevel:
        mod=o.modifiers.new('Small worn edge','BEVEL'); mod.width=bevel; mod.segments=1
        bpy.ops.object.modifier_apply(modifier=mod.name)
    parts.append(o)
    return o

def finish(name):
    bpy.ops.object.select_all(action='DESELECT')
    for o in parts: o.select_set(True)
    bpy.context.view_layer.objects.active=parts[0]
    bpy.ops.object.join()
    o=bpy.context.object; o.name=name
    bpy.context.scene.cursor.location=(0,0,0)
    bpy.ops.object.origin_set(type='ORIGIN_CURSOR')
    o['units']='metres'; o['purpose']='Static library prop; floor/base origin'
    parts.clear(); assets.append(o)
    bpy.ops.export_scene.fbx(filepath=str(FBX/(name+'.fbx')),use_selection=True,
        axis_forward='-Z',axis_up='Y',apply_unit_scale=True,bake_anim=False,
        object_types={'MESH'},use_mesh_modifiers=True)
    return o

def shelf():
    for x in (-.57,.57): box('Upright',(x,0,1.0),(.06,.36,2),wood)
    box('Back',(0,.167,1.02),(1.08,.025,1.9),wood)
    for z in (.12,.55,.98,1.41,1.94): box('Shelf',(0,0,z),(1.08,.36,.045),wood)
    box('Cornice',(0,0,1.99),(1.23,.39,.06),wood)
    box('Plinth',(0,-.01,.055),(1.12,.32,.09),metal)

def book(x,y,z,w,h,d,index):
    mat=covers[index%len(covers)]
    box('Pages',(x,y,z+h/2),(w-.012,d-.025,h-.018),paper,.001)
    for sx in (-1,1): box('Cover',(x+sx*(w/2-.003),y,z+h/2),(.006,d,h),mat,.001)
    box('Spine',(x,y-d/2+.004,z+h/2),(w,.008,h),mat,.002)
    for hz in (.18,.82): box('Spine band',(x,y-d/2-.001,z+h*hz),(w*.82,.003,.009),brass,.0005)
    box('Catalogue label',(x,y-d/2-.003,z+h*.31),(w*.68,.003,.028),paper,.0005)

def row(z=0, seed=1):
    rng=random.Random(seed); x=-.47
    for i in range(12):
        w=rng.uniform(.047,.075); h=rng.uniform(.25,.35)
        book(x+w/2,-.025,z,w,h,.22,i+seed); x+=w+.009

shelf(); finish('LibraryShelf_Empty')
shelf()
for i,z in enumerate((.1425,.5725,1.0025,1.4325)): row(z,10+i)
finish('LibraryShelf_Filled')
row(); finish('LibraryBooks_Row')
book(0,0,0,.055,.29,.21,0); finish('LibraryBook_Single')
for i in range(3):
    before=len(parts); book(0,0,0,.05,.28-i*.015,.20,i+1)
    for o in parts[before:]:
        o.rotation_euler[1]=math.pi/2
        p=o.location.copy(); o.location=(p.z-.14,p.y,.026+i*.056-p.x)
finish('LibraryBooks_Stack')
box('Tabletop',(0,0,.755),(1.8,.90,.05),wood,.012)
for x in (-.78,.78):
    for y in (-.34,.34): box('Leg',(x,y,.365),(.055,.055,.73),metal)
for y in (-.34,.34): box('Apron',(0,y,.66),(1.58,.045,.13),wood)
for x in (-.78,.78): box('End apron',(x,0,.66),(.045,.68,.13),wood)
finish('LibraryReadingTable')
box('Bookend base',(0,0,.006),(.14,.17,.012),metal,.002)
box('Bookend upright',(.064,0,.10),(.012,.17,.20),metal,.002)
finish('LibraryBookend')
box('Card box bottom',(0,0,.012),(.28,.20,.024),wood)
for x in (-.132,.132): box('Card box side',(x,0,.065),(.016,.20,.13),wood)
for y in (-.092,.092): box('Card box end',(0,y,.065),(.25,.016,.13),wood)
for i in range(6): box('Index divider',(0,-.065+i*.026,.085),(.235,.003,.135+(i%2)*.012),paper,.001)
box('Label holder',(0,-.104,.065),(.09,.008,.035),brass,.002)
box('Blank label',(0,-.109,.065),(.075,.002,.022),paper,.0005)
finish('LibraryCardBox')

# Review layout is separate from export coordinates; all exported origins are at base centre.
positions=[(-1.65,.8,0),(-.30,.8,0),(1.35,.8,.95),(1.95,.8,.95),
           (.50,-.85,.78),(.50,-.85,0),(-.05,-.85,.78),(1.12,-.85,.78)]
for o,pos in zip(assets,positions): o.location=pos
# A narrow display shelf supports the two loose book samples.
box('Review pedestal',(1.55,.8,.47),(1.1,.55,.94),material('Review slate',(.19,.22,.23)),.008)
parts.clear()
box('Review floor',(0,0,-.055),(200,200,.1),material('Review background',(.20,.23,.24)),0)
parts.clear()
scene=bpy.context.scene
scene.unit_settings.system='METRIC'
scene.render.engine='CYCLES'; scene.cycles.samples=32
scene.cycles.use_denoising=True
scene.world.color=(.35,.35,.35)
for name,pos,power,size in [('Key',(0,-3,6),1100,5),('Fill',(-4,-1,3),650,4),('Rim',(2,4,5),1000,3)]:
    bpy.ops.object.light_add(type='AREA', location=pos)
    o=bpy.context.object; o.name=name; o.data.energy=power; o.data.shape='DISK';o.data.size=size
    o.rotation_euler=(Vector((0,0,.8))-o.location).to_track_quat('-Z','Y').to_euler()
bpy.ops.object.camera_add(location=(5,-8,5))
camera=bpy.context.object; camera.rotation_euler=(Vector((0,0,1))-camera.location).to_track_quat('-Z','Y').to_euler()
camera.data.type='ORTHO';camera.data.ortho_scale=5.9;scene.camera=camera
scene.render.resolution_x=1400;scene.render.resolution_y=1000;scene.render.resolution_percentage=100
scene.render.image_settings.file_format='PNG'
scene.render.filepath=str(REVIEW/'LibraryKit.png')
manifest=[]
for o in assets:
    o.data.calc_loop_triangles()
    manifest.append({'name':o.name,'dimensions_m':list(o.dimensions),'triangles':len(o.data.loop_triangles),'materials':[m.name for m in o.data.materials]})
(REVIEW/'manifest.json').write_text(json.dumps(manifest,indent=2),encoding='utf-8')
bpy.ops.wm.save_as_mainfile(filepath=str(BLEND/'LibraryKit.blend'))
bpy.ops.render.render(write_still=True)
print('LIBRARY_KIT_COMPLETE',json.dumps(manifest))
