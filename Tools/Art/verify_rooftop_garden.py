import bpy,json
from pathlib import Path
results=[]
for p in Path(r'D:/Blender/THE OTHER SIDE OF US/FBX/RooftopGardenLowPoly_v01').glob('*.fbx'):
 bpy.ops.object.select_all(action='SELECT');bpy.ops.object.delete(use_global=False)
 bpy.ops.import_scene.fbx(filepath=str(p))
 meshes=[o for o in bpy.context.scene.objects if o.type=='MESH']
 assert meshes and all(len(o.data.vertices)>0 for o in meshes)
 results.append({'asset':p.name,'vertices':sum(len(o.data.vertices) for o in meshes),'polygons':sum(len(o.data.polygons) for o in meshes)})
Path('Docs/Previews/RooftopGarden-FBXCheck.json').write_text(json.dumps(results,indent=2))
assert len(results)==10
print('FBX_REIMPORT_PASS',len(results))

