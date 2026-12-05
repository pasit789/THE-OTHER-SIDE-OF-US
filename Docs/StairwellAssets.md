# Stairwell and rooftop access kit

Created 2026-12-05 in Blender 3.5 for Unity 6000.6.5f1.

## Assets
- SchoolStaircase: 12 concrete steps (0.18 m rise / 0.32 m tread), landing, plaster walls, slate dado, steel handrails and ceiling.
- StairLandingDoor: split wall, metal frame, permanently open door leaf and hardware.
- RooftopAccessHouse: plaster access house, slate plinth, window, roof overhang, canopy, light housing and drainpipe.

Flat-color URP/Lit materials match the low-poly school direction. No photo textures or third-party meshes. Door leaves are static, not animated.

## Storage
Authoring script: Tools/Art/build_stairwell.py.
Editable source: Art/Stairwell/Blend/StairwellKit.blend.
External source: D:/Blender/THE OTHER SIDE OF US/Blend/StairwellLowPoly_v01/.
Separate FBX exports: D:/Blender/THE OTHER SIDE OF US/FBX/StairwellLowPoly_v01/.
Unity models and materials: Assets/Models/StairwellLowPoly/.

## Integration
Existing greybox stair and access-house objects are retained inactive. Imported FBX rotations remain intact under placement parents. Static mesh colliders cover steps, walls, rails and doorway frame.
Hallway exit uses a narrow trigger in the upper doorway; rooftop return places the player on the upper landing at (0, 2.21, 30.2), facing down the stairs.
Existing world switching, notebook dialogue, puzzle and fade logic remain unchanged.

## Verification
Installer checks 12 tread surface heights and an unobstructed rooftop doorway, excluding triggers.
StairwellPlayCheck is an opt-in automated Play Mode test. It stages the player beyond the puzzle at the stair approach, then uses the normal third-person motor and actual scene triggers to ascend, travel to the rooftop, return through its doorway and descend.
See Docs/Previews/Stairwell-PlayCheck.txt for the successful run. This check covers world A only; it does not replay the puzzle, full classroom route, or human playtesting.
Unity review cameras: Stairwell-Unity.png and RooftopAccess-Unity.png.
