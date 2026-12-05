# Rooftop garden dressing — 2026-12-05

## Direction
A quiet school rooftop with a small gardening corner and shaded seating. Low-poly geometry and matte colors follow the existing school assets. The center remains open between the stair door, notebook bench and tank.

## Added
- Four slatted wood-and-steel benches.
- Twelve flower troughs and three individual plant pots.
- An open timber pergola over the west seating area.
- Metal grid fencing above the existing parapets.
- Paving joints, watering can, two bins, vent grilles/caps and tank ladder details.
- Nine URP materials and one shared faceted foliage mesh.

These decorations were authored directly with Unity geometry by Assets/Editor/DressRooftop.cs, not exported from Blender. Existing stair/access-house Blender assets remain unchanged. Everything is grouped under Rooftop garden dressing; existing gameplay targets and notebook placement remain unchanged. The original parapets provide edge collision. Fine fence wires, foliage and small trim have no colliders.

## Verification
DressRooftop checks six capsule-clearance samples on the intended route.
RooftopDecorPlayCheck walks eight waypoints in each world with the actual gameplay movement motor, verifies notebook height and checks for falling. It calls TrySwitchWorld directly; this does not retest the notebook input menu.
Screenshots use a temporary overview camera in Play Mode, without saving camera changes.
See Docs/Previews/Rooftop-Decor-Check.txt and Rooftop-Decor-WorldA.png / Rooftop-Decor-WorldB.png.
Human playtesting and performance profiling remain pending.

StairwellPlayCheck was rerun after decoration and passed ascent, rooftop entry, return through the access-house doorway and descent in world A. No gameplay scripts were changed.
