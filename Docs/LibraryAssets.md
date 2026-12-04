# Library low-poly kit — 2026-12-02

Created in Blender 3.5 using the existing classroom TeacherDesk.blend materials, Amber teak and Graphite enamel. Book covers use muted oxblood, sage, navy, ochre and charcoal with aged paper. Materials use flat colors; no image textures are required.

## Deliverables

- Source: `D:\Blender\THE OTHER SIDE OF US\Blend\LibraryLowPoly_v01\LibraryKit.blend`
- Eight independent exports: `D:\Blender\THE OTHER SIDE OF US\FBX\LibraryLowPoly_v01`
- Review image and verification reports: `D:\Blender\THE OTHER SIDE OF US\Review\LibraryLowPoly_v01`
- Reproduction script: `Tools/Art/build_library.py`. It refuses to overwrite an existing version.
- Round-trip verification script: `Tools/Art/verify_library.py`.

| Asset | Dimensions in metres (width × depth × height) | Triangles |
| --- | --- | --- |
| LibraryShelf_Empty | 1.23 × 0.39 × 2.02 | 440 |
| LibraryShelf_Filled | 1.23 × 0.39 × 2.02 | 15224 |
| LibraryBooks_Row | 0.8388 × 0.2245 × 0.3445 | 3696 |
| LibraryBook_Single | 0.055 × 0.2145 × 0.29 | 308 |
| LibraryBooks_Stack | 0.28 × 0.2045 × 0.162 | 924 |
| LibraryReadingTable | 1.8 × 0.9 × 0.78 | 396 |
| LibraryBookend | 0.14 × 0.17 × 0.20 | 88 |
| LibraryCardBox | 0.28 × 0.21 × 0.1585 | 572 |

## Validation and use

All eight FBX exports were reimported into Blender and checked for finite geometry, material assignments, dimensions and base height within 5 mm of zero. The review render was visually inspected. The filled shelf contains 48 books. For large quantities, prefer instancing shared book rows and profile material batches; the filled shelf has nine material slots. No collision geometry or LODs are included.

The source scene presents assets in a review layout. Exported FBXs have independent base origins and metre-scale geometry; review floor, pedestal, camera and lights are excluded. The initial modeling pass did not change game scenes. The subsequent Unity integration and checks are recorded below. GitHub publication has not been performed.

The world-space dimensions above and `verification.json` are authoritative; the build manifest's dimensions for the rotated book stack are measured before a final dependency-graph refresh.

## Unity integration — 2026-12-02

Imported all eight FBX models into Assets/Models/LibraryLowPoly with persistent URP materials. Placed six filled shelf modules along the existing library rows, one empty landmark shelf, one reading table and five small props in Hallway_Prototype. The library is part of the hallway scene, reached through its existing open entrance, not a separate scene transition. Old furniture is retained inactive. Original room geometry, lights and gameplay scripts are preserved.

The placement parent preserves each FBX's imported coordinate-system rotation. Shelf and table mesh colliders follow their geometry. The named Reading table renderer is retained so HallwayPlayer places the notebook at the correct height, approximately 0.805 m.

Automated Play Mode check passed 16 waypoints: entrance, aisle, approach to the reading table and exit in both worlds, including world A/B switching through the existing world-switch method. The starting position was staged at (16, 0.05, 24); subsequent movement used simulated W input through the real PrototypeThirdPerson motor and CharacterController. This is not a complete manual walkthrough from classroom spawn, and notebook menu input was not retested. Runtime notebook placement and floor support passed. Play Mode captures: Docs/Previews/Library-WorldA.png and Library-WorldB.png.

Unity geometry review additionally checks shelf and table collision rays. No GitHub push has been performed. The external progress board remains pending authentication in the available browser.

## Follow-up verification — 2026-12-04

The automated graphical Play Mode journey passed from the authored classroom spawn to the library and back to the classroom, with no test teleportation. It uses the real movement motor and colliders; it aims the camera at interaction targets and supplies keyboard state to the existing interaction handlers. Door travel uses the normal ray-checked TryTravel method. This is an automated integration check, not a manual user playtest.

Verified E opening, first-read label “พลิกไปอีกหน้า”, repeat labels “ข้ามไปอีกโลก” and “กลับโลกเดิม”, close-without-switching, world switching via number choices, Q remaining disabled, and world persistence/return spawn across classroom doors. Six notebook interactions passed across classroom and library. The rooftop route and wall minigame were not rerun in this follow-up.

Evidence: `Docs/Previews/Library-JourneyCheck.txt`. Reproduce in a dedicated graphical Unity Editor process with `-executeMethod LibraryJourneyCheck.Run`; this opt-in runner closes that Editor when it finishes. Headless batch mode cannot validate cursor-lock-dependent notebook input. The editor-only harness targets the Input System 1.19.0 dynamic input phase using reflection, because the phase-specific overload is internal. No gameplay logic was changed to make these checks pass.

A Git-tracked backup of the Blender source is included at `Art/Library/Blend/LibraryKit.blend`, outside Unity Assets. The original separate Blend/FBX directories on D: remain intact. The implementation was pushed to GitHub main as `c9d3213`. The original Brave profile's library progress row now records the installation, automated journey result and commit link; persistence was verified after reloading on 2026-12-04. Earlier pending-authentication/publication notes above are historical and resolved.
