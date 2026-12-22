import bpy, math
from pathlib import Path
from mathutils import Vector
base = Path(r'D:/Blender/THE OTHER SIDE OF US')
for folder in ('Blend','FBX'):
    (base/folder/'Echoes02').mkdir(parents=True, exist_ok=True)
out = Path.cwd()/'Assets/Resources/Echoes'
out.mkdir(parents=True, exist_ok=True)
for name in ('LostBag','LonelyMask'):
    bpy.ops.wm.read_factory_settings(use_empty=True)
    def material(label, rgb):
        m = bpy.data.materials.new(label)
        m.diffuse_color = (*rgb,1)
        return m
    dark = material('Ink',(.025,.033,.045))
    cloth = material('Olive',(.23,.27,.12))
    trim = material('Strap',(.115,.14,.072))
    brass = material('Brass',(.76,.42,.11))
    porcelain = material('Porcelain',(.52,.67,.69))
    def block(label,p,size,m,bevel=.015):
        bpy.ops.mesh.primitive_cube_add(size=1,location=p)
        o=bpy.context.object
        o.name=label
        o.dimensions=size
        bpy.ops.object.transform_apply(location=False,rotation=False,scale=True)
        o.data.materials.append(m)
        mod=o.modifiers.new('Chamfer','BEVEL')
        mod.width=bevel
        mod.segments=2
        bpy.ops.object.modifier_apply(modifier=mod.name)
        return o
    def link(label,a,b,width,m):
        v=Vector(b)-Vector(a)
        o=block(label,(Vector(a)+Vector(b))/2,(width,width*.58,v.length+.012),m,.004)
        o.rotation_euler=v.to_track_quat('Z','Y').to_euler()
    if name=='LostBag':
        block('Canvas',(0,0,.65),(.68,.38,.72),cloth,.11)
        block('Lid',(0,-.07,.89),(.71,.39,.28),trim,.085)
        block('Pocket',(0,-.22,.5),(.56,.16,.28),trim,.046)
        block('Zip',(0,-.304,.56),(.48,.018,.025),dark)
        block('Pull',(.14,-.32,.52),(.036,.022,.094),brass)
        block('Handle',(0,0,1.12),(.27,.055,.055),trim)
        for s in (-1,1):
            link('Loop',(s*.12,0,1),(s*.12,0,1.12),.052,trim)
            block('Clasp',(s*.22,-.267,.78),(.068,.034,.11),brass)
            for y in (-.12,.13):
                knee=(s*.51,y*2,.39 if y<0 else .33)
                link('Strap',(s*.25,y,.58),knee,.085,trim)
                link('Strap',knee,(s*.39,y*3,.045),.08,dark)
                block('Buckle',(s*.39,y*3,.045),(.124,.15,.085),brass)
    else:
        bpy.ops.mesh.primitive_ico_sphere_add(subdivisions=3,location=(0,0,1.32))
        face=bpy.context.object
        face.name='Plaster'
        for v in face.data.vertices:
            v.co.x*=.68*(1+.19*v.co.z)
            v.co.y*=.31
            v.co.z*=.89
        face.data.materials.append(porcelain)
        for s in (-1,1):
            link('Brow',(s*.07,-.32,1.65),(s*.43,-.266,1.51),.07,dark)
            link('Eye',(s*.1,-.322,1.4),(s*.39,-.273,1.32),.078,dark)
            link('Frown',(0,-.3,1.12),(s*.26,-.263,.98),.052,dark)
            for i in range(3):
                link('Ribbon',(s*(.38+i*.06),0,1.13),(s*(.27+i*.13),.06,.03+i*.1),.09,dark)
        link('Crack',(.33,-.28,1.33),(.23,-.307,1.22),.016,trim)
        link('Crack',(.23,-.307,1.22),(.35,-.274,1.1),.016,trim)
        # Use rigid weights so the hard edges of each buckle and strap stay crisp.
    joints = {'Core': ((0,0,.65),None)}
    for part in list(bpy.context.scene.objects):
        label = part.name.split('.')[0]
        side = 1 if part.location.x > 0 else -1
        row = 1 if part.location.y > 0 else -1
        bone = 'Core'
        if label in ('Strap','Buckle'):
            hip = f'Hip_{side}_{row}'
            knee = f'Knee_{side}_{row}'
            joints[hip] = ((side*.25,row*.12,.58),'Core')
            joints[knee] = ((side*.51,row*.24,.39 if row<0 else .33),hip)
            bone = hip if part.location.z > .4 else knee
        elif label == 'Ribbon':
            bone = 'Ribbon_' + part.name.replace('.','_')
            joints[bone] = ((part.location.x,0,1.13),'Core')
        group = part.vertex_groups.new(name=bone)
        group.add(list(range(len(part.data.vertices))),1,'REPLACE')
    bpy.ops.object.select_all(action='SELECT')
    bpy.ops.object.join()
    mesh = bpy.context.object
    mesh.name = name
    bpy.ops.object.origin_set(type='ORIGIN_CURSOR')
    bpy.ops.object.transform_apply(location=False,rotation=True,scale=True)
    rig = bpy.data.objects.new('EchoRig',bpy.data.armatures.new('EchoSkeleton'))
    bpy.context.collection.objects.link(rig)
    bpy.context.view_layer.objects.active = rig
    bpy.ops.object.mode_set(mode='EDIT')
    for label,(pivot,parent) in joints.items():
        joint = rig.data.edit_bones.new(label)
        joint.head = pivot
        joint.tail = Vector(pivot) + Vector((0,0,.12))
        if parent:
            joint.parent = rig.data.edit_bones[parent]
    bpy.ops.object.mode_set(mode='OBJECT')
    mesh.parent = rig
    mesh.modifiers.new('Skeleton','ARMATURE').object = rig
    bpy.ops.wm.save_as_mainfile(filepath=str(base/'Blend'/'Echoes02'/(name+'.blend')))
    for folder in (out,base/'FBX'/'Echoes02'):
        bpy.ops.export_scene.fbx(filepath=str(folder/(name+'.fbx')),axis_forward='-Z',axis_up='Y',add_leaf_bones=False,bake_anim=False)
