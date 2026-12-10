"""Build a school clock in metres, with its mounting plane at the origin."""
import bpy
import math
from pathlib import Path
from mathutils import Vector

root = Path(r"D:\Blender\THE OTHER SIDE OF US")
folders = {key: root / key / "SchoolWallClock_v01" for key in ("Blend", "FBX", "Review")}
for folder in folders.values():
    folder.mkdir(parents=True, exist_ok=True)

bpy.ops.wm.read_factory_settings(use_empty=True)

def finish(name, color):
    obj = bpy.context.object
    obj.name = name
    mat = bpy.data.materials.get(color[0]) or bpy.data.materials.new(color[0])
    mat.diffuse_color = (*color[1], 1)
    obj.data.materials.append(mat)
    return obj

steel = ("Painted slate", (.085, .15, .15))
cream = ("Warm enamel", (.84, .77, .60))
ink = ("Clock ink", (.045, .052, .05))
red = ("Muted oxblood", (.48, .09, .05))

def disk(name, radius, depth, y, material):
    bpy.ops.mesh.primitive_cylinder_add(vertices=48, radius=radius, depth=depth,
        location=(0, y, 0), rotation=(math.pi/2, 0, 0))
    return finish(name, material)

def bar(name, width, length, center, y, angle, material):
    bpy.ops.mesh.primitive_cube_add(size=1,
        location=(center*math.sin(angle), y, center*math.cos(angle)))
    obj = finish(name, material)
    obj.dimensions = (width, .002, length)
    bpy.ops.object.transform_apply(location=False, rotation=False, scale=True)
    obj.rotation_euler.y = angle

disk("Pressed metal casing", .22, .052, -.026, steel)
disk("Bezel lip", .215, .007, -.053, ink)
disk("Ivory dial", .202, .005, -.057, cream)
for i in range(60):
    major = i % 5 == 0
    bar("Hour index" if major else "Minute index", .009 if major else .003,
        .026 if major else .009, .175 if major else .184, -.061, i*math.tau/60, ink)
for name, width, length, y, angle, material in [
    ("Hour hand", .014, .100, -.065, 305, ink),
    ("Minute hand", .009, .147, -.069, 60, ink),
    ("Second hand", .004, .158, -.073, 171, red)]:
    bar(name, width, length, length/2-.012, y, math.radians(angle), material)
disk("Pin", .012, .005, -.077, red)
bpy.ops.object.select_all(action="SELECT")
bpy.context.view_layer.objects.active = bpy.data.objects["Pressed metal casing"]
bpy.ops.object.join()
clock = bpy.context.object
clock.name = "SchoolWallClock"
bpy.ops.object.origin_set(type="ORIGIN_CURSOR")
bpy.ops.object.transform_apply(location=False, rotation=True, scale=True)
bpy.ops.export_scene.fbx(filepath=str(folders["FBX"]/"SchoolWallClock.fbx"), use_selection=True,
    axis_forward="-Z", axis_up="Y", bake_anim=False)
scene = bpy.context.scene
bpy.ops.object.camera_add(location=(.32,-1,.19))
cam = bpy.context.object
cam.rotation_euler = (-cam.location).to_track_quat("-Z","Y").to_euler()
cam.data.type = "ORTHO"
cam.data.ortho_scale = .58
scene.camera = cam
scene.render.engine = "BLENDER_WORKBENCH"
scene.display.shading.color_type = "MATERIAL"
scene.display.shading.show_cavity = True
scene.render.resolution_x = scene.render.resolution_y = 640
scene.render.resolution_percentage = 100
scene.render.filepath = str(folders["Review"]/"SchoolWallClock.png")
bpy.context.view_layer.objects.active = clock
bpy.ops.object.select_all(action="DESELECT")
clock.select_set(True)
bpy.ops.wm.save_as_mainfile(filepath=str(folders["Blend"]/"SchoolWallClock.blend"))
bpy.ops.render.render(write_still=True)
