"""Round-trip exported FBX files and record world-space geometry checks."""
import bpy, json, math
from pathlib import Path
from mathutils import Vector
root=Path(r'D:\Blender\THE OTHER SIDE OF US')
results=[]
for path in sorted((root/'FBX/LibraryLowPoly_v01').glob('*.fbx')):
    bpy.ops.object.select_all(action='SELECT')
    bpy.ops.object.delete(use_global=False)
    bpy.ops.import_scene.fbx(filepath=str(path))
    meshes=[o for o in bpy.context.scene.objects if o.type=='MESH']
    assert len(meshes)==1, path.name
    o=meshes[0]
    pts=[o.matrix_world @ Vector(p) for p in o.bound_box]
    lo=[min(p[i] for p in pts) for i in range(3)]
    hi=[max(p[i] for p in pts) for i in range(3)]
    assert abs(lo[2])<.005, (path.name,'base off ground',lo)
    assert all(math.isfinite(v) for p in pts for v in p)
    assert all(m for m in o.data.materials)
    o.data.calc_loop_triangles()
    results.append({'file':path.name,'dimensions_m':[round(hi[i]-lo[i],4) for i in range(3)],
                    'triangles':len(o.data.loop_triangles),'materials':len(o.data.materials),'base_z':round(lo[2],5)})
assert len(results)==8
(root/'Review/LibraryLowPoly_v01/verification.json').write_text(json.dumps(results,indent=2))
print('VERIFIED_8_FBX',json.dumps(results))
