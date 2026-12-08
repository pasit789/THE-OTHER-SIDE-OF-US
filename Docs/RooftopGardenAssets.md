# Blender rooftop garden kit — 2026-12-06

Replaces the Unity primitive dressing with ten authored reusable low-poly meshes:
GardenBench, GardenPergola, FlowerTrough, FlowerPot, GardenFencePanel, RoofPaver, WateringCan, RooftopBin, RooftopVent and TankLadder.

Four benches, one pergola, twelve troughs and three pots retain the previous layout. Thirty-four fence panels form the perimeter. 288 two-metre pavers provide actual shallow seams; existing slab collision remains authoritative. Two bins, three vents, one can and one ladder complete the set.

Materials reuse Amber teak from ClassroomLowPoly and named StairwellLowPoly materials. Garden plants, soil, petals and terracotta use flat-color URP materials. Bevels have one segment, rods eight sides and foliage uses first-subdivision icospheres. No external textures or new dependencies.

## Sources
- Tools/Art/build_rooftop_garden.py
- Art/RooftopGarden/Blend/RooftopGardenKit.blend
- D:/Blender/THE OTHER SIDE OF US/Blend/RooftopGardenLowPoly_v01/
- D:/Blender/THE OTHER SIDE OF US/FBX/RooftopGardenLowPoly_v01/
- Assets/Models/RooftopGardenLowPoly/

The original Rooftop garden dressing is preserved inactive. Original vent boxes are also inactive. The notebook bench, tank interactions, access house, stair transition, parapets and slab are preserved. Plants and furniture use static mesh collision; fence decoration, pavers and ladder rely on existing structural collision.

## Review and checks
Blender review: Docs/Previews/RooftopGardenKit.png.
The installer checks imported bench dimensions and material shaders.
RooftopDecorPlayCheck exercises 16 movement waypoints across A/B, notebook height and no falling; it calls world switching directly rather than exercising the menu.
StairwellPlayCheck exercises the staged stair approach, rooftop transition, doorway return and descent in world A.
New run outcomes are recorded in the associated preview check files. Manual review remains with the owner.
