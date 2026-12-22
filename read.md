# บันทึกการติดตั้ง AI Agent Skills

วันที่ดำเนินการ 14 พฤศจิกายน 2026

โปรเจกต์ THE OTHER SIDE OF US

ตำแหน่ง Unity project และ Git root คือ `C:/672110109/GitHub/THE OTHER SIDE OF US/THE-OTHER-SIDE-OF-US`

## ผลงานรอบนี้

ติดตั้ง skills จาก GitHub 28 ตัว และสร้าง project-specific skills 5 ตัว รวม 33 ตัวใน `.agents/skills/` พร้อม `AGENTS.md` สำหรับกติกาการพัฒนาและการเลือก skill

งานรอบนี้เป็นการติดตั้งคำแนะนำให้ Codex ไม่มีการเปลี่ยน gameplay, scenes, prefabs, assets, `.meta`, package manifest หรือ ProjectSettings ตรวจ SHA-256 ของไฟล์เดิมที่ Git ติดตาม 109 ไฟล์แล้วตรงกับก่อนเริ่มงานทั้งหมด รายละเอียดอยู่ใน `.agents/skill-sources/verification.json`

## ตรวจโปรเจกต์ก่อนติดตั้ง

ก่อนเริ่มไม่พบ `AGENTS.md` และ `.agents/skills/` ใน Unity project root สถานะ Git ไม่มีไฟล์แก้ไขค้างอยู่ในขณะตรวจ

| รายการ | เวอร์ชันที่พบ |
| --- | --- |
| Unity Editor | 6000.6.5f1 หรือ Unity 6.6 |
| Input System | 1.19.0 |
| AI Navigation | 2.0.12 |
| Universal Render Pipeline | 17.6.0 |
| Shader Graph จาก packages-lock.json | 17.6.0 |
| uGUI | 2.6.0 |
| Timeline | 6.6.0 |
| Test Framework | 1.8.0 |
| Visual Scripting | 1.9.11 |
| Rider integration | 3.0.38 |
| Visual Studio integration | 2.0.26 |
| Version Control integration | 2.12.4 |

โครงสร้างเดิมประกอบด้วย `Assets/Scripts`, `Assets/Editor`, `Assets/Scenes`, `Assets/Materials`, `Assets/Settings`, `Packages` และ `ProjectSettings` มีฉาก SampleScene, Classroom_Prototype, Hallway_Prototype และ Rooftop_Prototype รวมถึงระบบประตู การเฟดเปลี่ยนฉาก และตัวควบคุมผู้เล่นเดิม

## แหล่งติดตั้งและการตรึงเวอร์ชัน

ติดตั้งจาก commit ที่ตรวจพบจริง เพื่อให้ตรวจย้อนกลับและติดตั้งซ้ำได้โดยไม่ขึ้นกับการเปลี่ยนแปลงของ main

| Repository | Commit | สิทธิ์การใช้งาน | จำนวน |
| --- | --- | --- | --- |
| Unity-Technologies/unity-agent-plugin | `2d68641b24055d9845cb2804bf5a331cc2ff98d9` | Unity Companion License สำหรับ Unity-dependent projects | 10 |
| gamedev-skills/awesome-gamedev-agent-skills | `c6ca6c41c839b68319ffc08430b99ab768debc32` | Apache-2.0 พร้อม NOTICE | 18 |

ดูแหล่งต้นทางได้ที่ [Unity Agent Plugin](https://github.com/Unity-Technologies/unity-agent-plugin) และ [Awesome Gamedev Agent Skills](https://github.com/gamedev-skills/awesome-gamedev-agent-skills)

เก็บชื่อ repository, commit, path ต้นทาง, SHA-256 และการปรับ metadata ไว้ใน `.agents/skill-sources/manifest.json` เก็บข้อความ license และ NOTICE ที่ `.agents/skill-sources/licenses/`

## Installed Skills

### จาก Unity Technologies

| Skill | หน้าที่ |
| --- | --- |
| `ui-imgui` | แก้ OnGUI, EditorWindow และ Inspector เหมาะกับ UI ต้นแบบเดิม |
| `ui-ugui` | Canvas, RectTransform, layout และ prefab UI |
| `optimize-text-mesh-pro` | ฟอนต์ fallback, atlas, คุณภาพและประสิทธิภาพ TMP |
| `urp-postprocessing` | Volume, bloom, tonemapping, vignette และการตั้งค่า URP |
| `shader-graph-create-custom-node` | สร้าง Shader Graph node จาก HLSL reflection |
| `validate-urp-render-graph-renderer-feature` | ตรวจ RendererFeature และ Render Graph ของ Unity 6 |
| `audio-setup-mixers` | จัด AudioSource เข้ากลุ่ม Audio Mixer ที่มีอยู่ |
| `unity-cli` | ค้นคำสั่ง Unity CLI และ workflow สำหรับ build/test/editor |
| `unity-pipeline` | ควบคุม Editor สดเมื่อมี Pipeline package และ connection พร้อม |
| `unity-package-management` | ตรวจและจัดการ UPM packages เมื่องานนั้นต้องการ |

### จาก Gamedev Skills

| Skill | หน้าที่ |
| --- | --- |
| `unity-csharp-scripting` | MonoBehaviour, lifecycle, serialization และตรวจ GUID |
| `unity-input-system` | Input Actions, PlayerInput และ action maps |
| `unity-animation` | Animator, blend tree, root motion และ humanoid IK |
| `unity-physics` | Rigidbody, CharacterController, collision และ physics timing |
| `unity-scriptableobjects` | reusable data และการแยก definition ออกจาก runtime state |
| `unity-navmesh` | NavMeshSurface, NavMeshAgent, links และการตรวจเส้นทาง |
| `camera-systems` | follow, orbit, camera collision และความลื่นตาม frame rate |
| `dialogue-systems` | branching dialogue, conditions, choices และ variables |
| `visual-novel` | presentation ของเรื่องเล่า backlog, skip และเส้นทางเรื่อง |
| `rpg` | progression, quest และโครงสร้างระบบ RPG |
| `game-ai` | เลือก FSM, behavior tree, utility หรือ GOAP และระบบรับรู้ |
| `save-systems` | save slots, atomic writes และ versioned migration |
| `level-design` | ขนาดพื้นที่ตาม controller, gating และ pacing |
| `audio-design` | ออกแบบเสียง spatial cues และการจัดเสียงตามการเล่น |
| `game-ui-ux` | HUD, readability, focus, scaling และ accessibility |
| `performance-optimization` | profiling และแยกสาเหตุ CPU/GPU/GC |
| `shader-programming` | คณิตศาสตร์ shader และแนวทางแปลง GLSL/HLSL |
| `game-docs` | GDD และเอกสาร feature ที่เชื่อมกับสถานะโค้ดจริง |

## Created Custom Skills

ตรวจรายการ skills ในสอง repository แล้วไม่พบตัวที่ตรงขอบเขตเฉพาะเกมครบถ้วน จึงสร้างดังนี้

| Skill | เงื่อนไขใช้งานและขอบเขต |
| --- | --- |
| `psychological-combat` | งาน turn-based psychological encounter ใช้ Attack, Defend, Talk และ Memory พร้อม emotional enemies และทางจบด้วยการสื่อสาร |
| `relationship-system` | งาน affection, trust, relationship progression และผลของตัวเลือกต่อเนื้อเรื่อง |
| `memory-system` | งานค้นพบความทรงจำ การตีความ และการใช้ใน dialogue/combat |
| `horror-director` | งาน horror events, URP atmosphere, sound triggers, cooldown และ tension pacing |
| `unity-third-person-controller` | งาน third-person movement ที่ผู้ใช้ร้องขอ ใช้ Input System และระบบชนเดิมร่วมกับ camera-relative movement |

ตัวที่ห้าเพิ่มเพื่อครอบคลุมหัวข้อ third-person controller ที่ร้องขอ เนื่องจากพบ camera-systems แต่ไม่พบ skill controller แบบ third-person โดยตรง การติดตั้ง skill นี้ไม่ได้เปลี่ยนตัวควบคุมผู้เล่นจาก first-person

ทุก custom skill มี YAML frontmatter, activation description, ขั้นตอนทำงาน, ขอบเขตความรับผิดชอบ, การเชื่อมกับระบบอื่น และแนวทางตรวจผล

## Folder Structure

```text
THE-OTHER-SIDE-OF-US/
├── AGENTS.md
├── read.md
├── README.md                       คู่มือเกมเดิม
├── .agents/
│   ├── skills/
│   │   ├── unity-csharp-scripting/SKILL.md
│   │   ├── unity-input-system/SKILL.md
│   │   ├── psychological-combat/SKILL.md
│   │   ├── relationship-system/SKILL.md
│   │   ├── memory-system/SKILL.md
│   │   ├── horror-director/SKILL.md
│   │   ├── unity-third-person-controller/SKILL.md
│   │   └── skill อื่นตามตาราง รวม 33 โฟลเดอร์
│   └── skill-sources/
│       ├── selections.json
│       ├── manifest.json
│       ├── project-before.json
│       ├── verification.json
│       └── licenses/
├── Assets/
├── Packages/
└── ProjectSettings/
```

ไฟล์ references, scripts และ agents/openai.yaml ของ upstream อยู่ใน skill ของตัวเองตามที่ต้นทางจัดไว้ ไม่มี skill ติดตั้งใน Assets และไม่มีการติดตั้ง skills แบบ global

## AGENTS.md Configuration

`AGENTS.md` ระบุให้เลือกและอ่าน relevant skills ก่อนลงมือ ยึด Unity และ package versions จริง ใช้ C# ที่แยกความรับผิดชอบชัดเจน และใช้ ScriptableObjects สำหรับ reusable authored data

กำหนดให้รักษา scene, prefab, asset, `.meta`, GUID และงานเดิมของผู้ใช้ ตรวจ callback lifecycle, event cleanup, static reset, input ownership และ scene transitions รวมถึงหลีกเลี่ยง dependency ที่ไม่จำเป็น

มีตารางแยกหน้าที่ของ skills ที่มีเนื้อหาเกี่ยวข้องกัน เช่น game-ai ดูการตัดสินใจ ส่วน unity-navmesh ดูการเดินทาง, audio-design ดูการออกแบบ ส่วน audio-setup-mixers ดู routing และ psychological-combat ดู turn resolution ส่วน dialogue-systems ดู conversation graph

ระบุให้ตรวจ schema ของ Unity CLI จริงก่อนใช้คำสั่ง เพราะเอกสารบาง skill อ้างอิง Pipeline คนละรุ่น โดยเฉพาะรูปแบบ script eval พร้อมระบุให้ทดสอบตามผลกระทบและแยกผลตรวจอัตโนมัติออกจากการดูภาพหรือฟังเสียงจริง

## Installation Verification

- ตรวจ `SKILL.md` ครบ 33 ตัวด้วย `quick_validate.py` จาก skill-creator ผ่านทั้งหมด
- ชื่อ skill ไม่ซ้ำ และชื่อโฟลเดอร์ตรงกับ frontmatter ทุกตัว
- เก็บ SHA-256 ของไฟล์ทั้งหมดในแต่ละ skill และ source commit ใน manifest
- ตรวจ relative links ของเอกสารประกอบ โดยแยก links ตัวอย่างใน game-docs templates ออกจากไฟล์ที่ต้องมีจริง
- ตรวจ syntax และ imports ของ Python helpers สองไฟล์ที่มากับ upstream โดยไม่ได้เรียกใช้ helpers เหล่านั้นกับโปรเจกต์
- ตรวจรูปแบบตำแหน่งติดตั้งตามเอกสาร discovery ของ Codex และตรวจการอ้างอิงใน AGENTS.md
- ตรวจ SHA-256 ไฟล์เดิมที่ Git ติดตาม 109 ไฟล์ ไม่มีไฟล์เปลี่ยนแปลงจากงานติดตั้งนี้
- ไม่ได้เปิด Unity เพื่อ compile หรือ Play Mode เพราะรอบนี้เพิ่มเฉพาะ agent guidance

Codex ค้น `.agents/skills/` จาก working directory ไล่ขึ้นไปยัง repository root ดังนั้นควรเปิด Codex ที่โฟลเดอร์ Unity project `THE-OTHER-SIDE-OF-US` โดยตรง แชตที่เริ่มจากโฟลเดอร์แม่ `THE OTHER SIDE OF US` จะไม่ค้น skills ในโฟลเดอร์ลูกโดยอัตโนมัติ การตรวจครั้งนี้ยืนยันโครงสร้างไฟล์ตามกติกา discovery แต่ยังไม่ได้ยืนยันรายการ loaded skills ของแชตใหม่ใน Unity root [เอกสาร Codex Skills](https://learn.chatgpt.com/docs/build-skills)

หลังเปิดโปรเจกต์ถูก root ให้ใช้ skills ในเทิร์นถัดไป เช่น `$unity-input-system` หรือ `$psychological-combat` หากรายการยังไม่ปรากฏ ให้เปิดแชตใหม่หรือ restart Codex

## Errors, Compatibility and Missing Dependencies

1. คำสั่ง `python` ชี้ไป WindowsApps alias ที่เรียกไม่ได้ จึงใช้ Python ที่ติดตั้งจริง `C:/Users/OS/AppData/Local/Python/pythoncore-3.15-64/python.exe`
2. Python 3.15 ไม่มี PyYAML และไม่พบ binary wheel ที่ตรงรุ่น จึงดาวน์โหลด wheel ของ PyYAML 6.0.3 แล้วใช้เฉพาะไฟล์ Pure Python ในพื้นที่ตรวจสอบชั่วคราว ไม่ได้โหลด binary extension หรือติดตั้ง global ตัว validator ทำงานผ่านแล้ว
3. Upstream สอง skills ใช้ top-level `required_packages` ซึ่ง validator ของ Codex ไม่รองรับ จึงย้ายคีย์ไป `metadata.required_packages` ใน shader-graph-create-custom-node และ urp-postprocessing โดยรักษาค่า requirement เดิม และบันทึกการปรับไว้ใน manifest
4. Skills ชุมชนหลายตัวอ้างอิง Unity 6.3 และ Input System 1.20.x ขณะที่โปรเจกต์ใช้ 6.6 และ 1.19.0 จึงต้องตรวจ API กับแพ็กเกจจริงก่อนใช้ตัวอย่าง ไม่ได้อัปเกรดโปรเจกต์เพื่อให้ตรงตัวอย่าง
5. มี Unity CLI executable แต่ไม่พบ `com.unity.pipeline` ใน manifest/lock จึงยังไม่รับรอง workflow ควบคุม Editor สดของ unity-pipeline และ audio-setup-mixers การติดตั้ง package นี้อยู่นอกงานเพิ่ม skills รอบนี้
6. Cinemachine, Ink, Yarn Spinner และ audio middleware ไม่ใช่ dependency ที่จำเป็นสำหรับการโหลด skills และยังไม่ได้ติดตั้ง ตัวอย่างที่ใช้เครื่องมือเหล่านี้ต้องเลือกตามงานภายหลัง
7. บาง discipline skills มีตัวอย่าง Godot หรือ GLSL ใช้เป็นแนวทางการออกแบบและแปลงให้เข้ากับ Unity C#/URP ตาม AGENTS.md
8. ความพร้อมในการอ่าน skill และผ่าน frontmatter validation ไม่ได้พิสูจน์ว่า code example ทุกตัวทำงานบน Unity 6000.6.5f1 แล้ว ต้อง compile และทดสอบเมื่อมีงาน implementation จริง

การติดตั้งจาก GitHub ทั้งสองแหล่งสำเร็จ ไม่มี skill ที่เลือกไว้ติดตั้งล้มเหลว รายการที่ขาดจากต้นทางถูกครอบคลุมด้วย custom skills และบันทึกชื่อแยกจาก upstream อย่างชัดเจน


## Expanded prototype layout — 2026-11-14

The playable Classroom, Hallway and Rooftop scenes are expanded using `Assets/Editor/ExpandPrototypeSpaces.cs`. The editor menu is Tools > The Other Side > Expand Prototype Spaces. Each scene has an `Expanded prototype spaces` marker, so rerunning the menu skips already processed scenes.

- Classroom grows from 12 × 14 to 12 × 20 metres. The original notebook, reply, front door and arrival point stay in place. Two extra rows of desks occupy the expanded area.
- Hallway uses 4-metre modules, 3.6-metre wall height, loops, intersections and two dead ends. The direct corridor is partitioned at z = 10, so reaching the stairs requires a side route. The former hallway structure is retained inactive. Stair steps, landing, classroom door objects and scene-exit triggers remain active.
- The route starts in classroom wing A, crosses into the library junction at (8, 4), then can return through (8, 12) to the northern classroom corridor. The longer loop reaches science wing C at (24, 12), reconnecting at z = 20. Dead ends at (16, 24) and (32, 20) provide space for echo objects and memories. Coordinates here are Unity x/z metres.
- Empty, named GameObjects mark candidate world-shift gate, echo-object, memory and encounter locations. These are authoring anchors for future puzzles.
- Rooftop grows from 20 × 24 to 32 × 36 metres, with a meeting bench and final-message marker. Existing stairwell and scene-travel positions remain in place.

The editor helper checks floors and uses capsule casts with the player's 0.3-metre radius to verify reachability of all hallway modules before saving. The school layout remains a greybox for playtesting.


### World-space labels removed — 2026-11-14

Disabled all eight Wayfinding text objects in Hallway_Prototype at the user’s request because the labels appeared reversed. Removed the label-generation calls and TextMesh helper from ExpandPrototypeSpaces. Puzzle authoring markers remain named in the Hierarchy.


### Prototype roofs — 2026-11-14

Added a classroom roof covering 12.4 × 20.4 metres at y = 4.1 and a staircase roof with upper wall infill in Hallway. Roof meshes use the existing Ceiling material and BoxColliders. Hallway modules already have ceilings. Scene object IDs and root references were checked after editing. Unity execution was unavailable because the temporary validation project had been removed, so visual and Play Mode verification remain pending.


### Roof reference repair — 2026-11-14

The initial direct scene edit assigned roof file IDs above the signed 64-bit limit by incrementing the reserved SceneRoots ID. This prevented reliable Unity loading. Reassigned only the newly added roof objects and their components to unique valid IDs, updating all matching references in Classroom and Hallway.
`VerifyRoofs.Run` completed in Unity 6000.6.5f1 with exit code 0. Both scenes loaded successfully and the roofs passed active-renderer, mesh, material and upward collision checks. Visual Play Mode review remains pending.


### Q world shift and hallway crowd — 2026-11-14

World switching uses Q in Classroom, Hallway and Rooftop, with matching HUD instructions. HallwayPlayer spawns five Capsule students when the hallway starts. Each uses a CharacterController capsule for solid collisions, a waypoint patrol, varied walking speed and short pauses. Blocked students wait and retrace their current segment. Students hide and disable collision in the other world, then return to their previous positions in the real world. The crowd is generated during Play Mode and is scoped to the hallway scene.
Unity 6000.6.5f1 Play Mode validation passed with exit code 0. All five NPCs moved from their spawn positions, remained above the floor, hid with their colliders in the other world, and returned in the real world. CharacterController.minMoveDistance is zero to support small frame times. Physical keyboard input and visual appearance still need manual review.


### Third-person movement and sprint — 2026-11-14

ClassroomPrototype and HallwayPlayer now use PrototypeThirdPerson for movement and the camera. The player has a visible capsule body. Mouse movement controls yaw and pitch, WASD moves relative to camera yaw, and Left Shift selects 6 m/s sprint over 3.5 m/s walking. The camera follows up to 3 metres behind the character and uses sphere casts to retract at obstacles. The body hides when the camera is very close. Q still switches worlds.

Door and classroom interactions now measure reach from the character while aiming through the camera. The camera remains a child of the player so existing scene travel can locate the CharacterController. Movement pauses for classroom dialogue and scene fades.

Unity compiled successfully. Automated setup checks found the capsule and a valid camera distance in all three scenes. A Play Mode test with simulated W and Left Shift measured a run/walk ratio of 1.714283. The five-NPC movement/world-visibility regression passed. Temporary Edit Mode setup checks emitted Destroy-in-edit-mode warnings because they invoked runtime setup outside Play Mode. Visual camera behavior, stair travel and actual keyboard interaction still require manual playtesting.


### Classroom ceiling lighting — 2026-11-16

Added eight ceiling fixtures in two rows at x = -3 and 3 metres, with four positions along the classroom. Each fixture has a housing, emissive panel and downward spotlight. Normal-world lights use warm white, intensity 4, range 8 metres and a 110-degree outer cone. Two central lights cast soft shadows. ClassroomPrototype caches the authored light settings, switches to cool blue at 35 percent intensity in the other world, and restores the authored settings in the real world.

Unity 6000.6.5f1 compiled, created and saved the classroom scene successfully, and verified eight light components. The saved scene, material and metadata were copied back from the isolated validation project. Visual Play Mode review is pending. The editor menu Tools > The Other Side > Add Classroom Ceiling Lights skips a scene that already contains the fixture group.

### Hallway world-shift light puzzle — 2026-11-16

Implemented the hallway prototype puzzle without replacing the existing maze or scene routes.

- The existing partition at (0, 1.8, 10) blocks movement in World A. Q changes to World B, disables its solid collider, and shows a translucent outline. Its frame remains solid in both worlds.
- Before returning to World A, the player's full capsule is checked against a trigger-only copy of the gate, including a 0.02-metre clearance margin. If the capsule overlaps, the switch is rejected, the player stays in World B, and a message asks them to move clear. The gate outline flashes red. This uses a capsule overlap query against an always-available sensor; direct penetration checks against the disabled gate did not pass validation in this project.
- Read the entry note at x = 1.25, z = 8 with E. Cross the gate in World B and read the request notebook at x = 1.25, z = 12. The three switches are on the east wall around z = 15.2–16.8.
- Inspect the panel in World B for the order: square, circle, diamond. Return to World A and press E while aiming at each corresponding switch. The sequence is switch indices 1, 0, 2. Incorrect input resets the sequence; after two mistakes, the hint appears directly. There is no timer or permanent failure.
- Completing the sequence opens the gate in both worlds and activates three lights toward the rooftop stairs. Read the notebook again in World B for the reply.
- PrototypeProgress retains the selected world, notebook state, sequence progress, mistakes, completion and reply across classroom, hallway and rooftop travel. State resets when starting a new Play session. This is not a disk save system.
- Existing Q controls, third-person movement, Left Shift running, doorway return positions, staircase fades, roofs and five hallway students remain in place. No new packages were installed. No world-space room or location labels were added.

Implementation: Assets/Scripts/HallwayLightPuzzle.cs, PrototypeProgress.cs, HallwayPlayer.cs and ClassroomPrototype.cs; Assets/Scenes/Hallway_Prototype.unity; Assets/Materials/HallwayPuzzle/. The targeted editor helper Assets/Editor/CreateHallwayLightPuzzle.cs creates the puzzle only if it is absent.

Validation: Unity 6000.6.5f1 compiled the scripts and ran Play Mode in an isolated project copy, exiting with code 0. All 47 assertions passed, including solid/passable gate movement, repeated rejected world switches, capsule-edge overlap, note/switch interaction rays, incorrect sequences and hints, partial progress after real classroom door travel, permanent completion, rooftop fade travel and return, and retained NPC population. Test code and concise results are preserved under Tools/Validation/. These are automated state and collision checks, not a full visual or audio playthrough. git diff --check was run for authored changes. The main open Editor was not closed and unsaved scenes were not overwritten through Editor automation.

### Library greybox — 2026-11-18

The hallway now opens into a 12 × 10 metre library at the end of the branch through (16, 24). Its 2.6 metre entrance leads between three bookcases to a reading table with a greybox plank. Two ceiling lights use the hallway lighting system. The plank is a prop for the proposed repair task. Scene IDs and parent links were checked offline.

### Desk repair minigame
In Hallway Play Mode, switch to world B in the library. Aim at the loose plank on the reading table and the leg beside the shelves and press E for each. Take both to the broken desk just before the rooftop stairs. Press E, drag each part into its outline and right-click while dragging to rotate. Press Space in the green zone three times. Escape stores fitted parts and successful strikes for this play session. Completing the repair places a walkable deck across the gap. This replaces the three-switch activity. The repair props and gap are assembled when Hallway starts.

### Hallway wall seal — 2026-11-19
The desk and floor gap have been replaced by a solid wall before the stairs. Collect five fragments in world B in distinct hallway branches. Fit their engraved faces into five matching slots, then strike three progressively harder beats to release the wall in both worlds. The hallway floor stays continuous throughout the task.

### Classroom chair models — 2026-11-19
All fifteen student chairs use linked instances of Assets/Models/StudentChair.fbx. The original chair positions and seat/back collision boxes are retained. Unity reloaded the classroom in an isolated project and verified 20 meshes per chair, seat dimensions, and backrest direction.

### Low-poly classroom art — 2026-11-20
The classroom uses five Blender-authored low-poly FBX assets: 15 student desks, a teacher desk, the teaching board, six window-wall modules and 40 parquet modules. Unity reloaded the scene and verified 63 linked model instances. Play Mode previews captured from the same camera angle in both lighting states are in Docs/Previews.

### 2026-11-20 — รายการรอนำขึ้นเว็บ Progress

- ห้องเรียน Greybox และการโต้ตอบ: เดิน มอง อ่านโน้ต ฝากข้อความและอ่านคำตอบในอีกโลก มีตัวเลือกบทสนทนาต้นแบบ
- การควบคุม: กล้องบุคคลที่สาม วิ่งด้วย Left Shift สลับโลกด้วย Q และแสดง E ข้างวัตถุที่เล็ง
- ฉากและการเดินทาง: ห้องเรียน โถงเขาวงกต ห้องสมุดภายในโถง และดาดฟ้า เดินกลับทางประตูได้ บันไดเฟดดำก่อนเปลี่ยนฉาก
- โถง: นักเรียนเดินลาดตระเวน 5 คน ระบบกันสลับโลกทับประตูกั้น และจำความคืบหน้าระหว่างฉากในรอบเล่น
- ปริศนาปัจจุบัน: เก็บเศษกำแพง 5 จุดในโลก B ประกอบชิ้นส่วนและกดจังหวะปลดผนึก 3 ครั้ง คอมไพล์ผ่าน รอเล่นเส้นทางครบด้วยมือ
- ศิลป์: โมเดล Blender/FBX 6 แบบ วางในห้องเรียน 78 ตำแหน่ง เก้าอี้ 15 โต๊ะนักเรียน 15 โต๊ะครู 1 กระดาน 1 พื้น 40 และผนังหน้าต่าง 6 ชุด จัดแสงโลก A/B และเรนเดอร์เปรียบเทียบใน Play Mode แล้ว
- GitHub ยืนยันถึง f200d6f (เก้าอี้และปริศนากำแพง) ชุดศิลป์ห้องเรียนล่าสุด 5 แบบอยู่ในเครื่อง ขั้นทดสอบการเดินและอ่านโน้ตหลังเปลี่ยนโมเดลยังรอดำเนินการ
- Encounter และเดโม 15 นาทียังไม่ยืนยันว่าเสร็จ

บันทึกลงบอร์ดแล้วใน Brave วันที่ 20 พฤศจิกายน 2026 และตรวจหลังโหลดใหม่: เสร็จ 8/27 (30%) กำลังทำ 6 ติดปัญหา 0 บอร์ดรุ่นนี้เก็บข้อมูลเฉพาะเบราว์เซอร์ ภาพยืนยันอยู่ที่ Docs/Previews/Progress-board.jpg

### Classroom fittings
Added three low-poly Blender/FBX assets. Unity reloaded the classroom and verified 69 linked instances: one door, eight twin-tube fixtures and sixty acoustic ceiling modules. The doorway collider and all eight original lights are active. Manual traversal remains untested.

### Classroom door reference revision

Replaced the classroom door FBX with a low-poly asymmetric timber double door, frosted transom, vertical vision panel, metal protection plates and lever handle. Source, export and review render are stored separately under the ClassroomDoorRevision_v01 folders. Unity batch validation of the classroom scene found five URP mesh renderers and an enabled door collider. Play Mode travel was not retested.

### Round twin-tube classroom lights

Revised all eight classroom fixtures with paired cylindrical tubes, rounded sockets and folded reflectors. Enabled emission on the tube material. Unity batch validation verified eight fixture instances and eight enabled lights. Blender source, FBX and preview are archived separately under RoundTubeRevision_v01. Play Mode visual review is pending.

### Hallway seal Play Mode verification

Automated input opened the notebook, crossed into world B, collected all five fragments, rotated and fitted them, and landed three timed hits to open the barrier. The capture positions the player near each target. See Docs/Previews/HallwaySeal-PlayMode.mp4 for the 14-second recording.

### Library assets — 2026-12-02

Created eight low-poly library assets in Blender with the existing classroom wood/metal materials: empty and filled shelves, book row, single book, stacked books, reading table, bookend and borrowing-card box. Blender source and FBX exports are stored separately under D:\Blender\THE OTHER SIDE OF US in LibraryLowPoly_v01 folders. All eight FBXs passed Blender reimport checks; the review render was visually inspected. See Docs/LibraryAssets.md for dimensions and validation. Unity integration and GitHub publication are pending.

Progress-board update is pending: the available browser reached "Sign in required" at the existing progress website. The previously used Brave browser was not connected. Once the original browser profile is available, record library modeling/export as complete and Unity placement/testing as pending; do not mark the entire library scene complete.

### Library Unity integration — 2026-12-02

Imported the eight library models with URP materials and placed seven shelf modules, the reading table and five props in Hallway_Prototype. Original greybox furniture is preserved inactive. Automated Play Mode traversal passed 16 waypoints through the entrance and aisle to the table and back in worlds A and B. The start was staged near the entrance; actual movement and collision were used after that. Notebook placement passed; notebook menu input and the full route from classroom were not retested. See Docs/LibraryAssets.md and Docs/Previews/Library-WorldA.png / Library-WorldB.png. GitHub push is pending.

Pending progress-board update supersedes the earlier pending placement status: modeling and Unity placement are complete locally, automated library route testing passed, full manual playtest remains pending. The board still requires authentication in the available browser.

### Library follow-up verification — 2026-12-04

Completed the graphical automated route from the authored classroom spawn through its door to the hallway/library and back through the classroom door, without test teleportation. Six notebook menu interactions passed, including first/repeat labels, cancellation and switching; Q remained disabled. World state and classroom return spawn were preserved. The test uses simulated keyboard input through existing handlers and real movement/collision, not manual play. Rooftop and the wall puzzle were not rerun. Evidence is saved in Docs/Previews/Library-JourneyCheck.txt.

The original Brave profile restored progress-board access; the earlier authentication blocker is resolved. A Blender source backup is included under Art/Library/Blend. This change includes the library kit and the previously requested Inspector-editable dialogue fields. The pre-existing Tube phosphor.mat working-copy change is intentionally excluded from publication.

Published the library implementation and verification evidence to GitHub main at c9d3213. Updated the existing library progress row with the full test result and commit link, then reloaded the page and verified persistence on 2026-12-04. Earlier pending progress-board and publication notes for the library are resolved.

## 2026-12-05 — Stairwell and rooftop access assets
Created three Blender/FBX assets and integrated them into Hallway_Prototype and Rooftop_Prototype. Preserved greybox objects inactive, existing gameplay and unrelated Tube phosphor.mat edits. Details and verification scope: Docs/StairwellAssets.md. Local changes only; no GitHub push requested for this task.

## 2026-12-05 — Rooftop garden dressing
Added low-poly garden planters, four benches, pergola, safety fencing, paving seams and service props directly in Unity. Details: Docs/RooftopDecor.md. Play Mode passed 16 walking waypoints across worlds A/B, notebook placement, and the stair/door round trip in world A. Updated and verified the existing progress-board row. Human playtest pending; no commit or push performed.

## 2026-12-06 — Blender rooftop garden replacement
Authored ten reusable low-poly models and replaced the temporary Unity decoration at the existing positions. Reused school wood and stairwell materials. Blender source and FBX exports are stored separately under D:/Blender/THE OTHER SIDE OF US, with a source backup under Art/RooftopGarden/Blend. FBX re-import passed all ten models; Unity imported scale/material checks and 16 movement waypoints in A/B passed. Progress board updated and verified. See Docs/RooftopGardenAssets.md. Local only; not pushed.

## 2026-12-08 — Virginia visual reference

Use [Virginia by Variable State](https://www.variablestate.com/projects/virginia) as a reference for painterly lighting, color and cinematic framing. Keep the stylized low-poly geometry and Thai school setting.

- World A uses warm afternoon light, cream walls and tea-colored wood. World B shifts toward cool blue-gray with longer shadows. Keep doors, notebooks and puzzle fragments readable from the third-person camera.
- Opening encounter concept A1 is a faded olive school backpack that walks on its straps. Simplify fabric wear and use a clear crouch before the lunge to telegraph the attack.
- Loneliness boss concept B1 uses a blue-gray plaster mask with knitted brows, downcast eyes, pressed lips and a crack below one eye. Introduce the boss alone on the rooftop bench in a wide shot, then move closer as it looks up.
- First visual test: compare the same rooftop bench shot in Worlds A and B. Check the mood, the route and which objects stand out from the gameplay camera. This is an art direction note. The lighting test is pending.

### World B classroom staging
Seven existing chairs along the outer desk rows shift when the notebook changes worlds. Two chairs tip onto their sides. The central notebook desk and the route to the hallway door retain their authored positions. Returning to World A restores the chairs.

### World B hallway and rooftop dressing
Three spills of library books and card boxes sit along the corridor edges. On the rooftop two peripheral benches, three pots and the watering can have alternate poses. The notebook bench, stair exits and five repair pickups retain their original positions. The rooftop movement check passed 16 waypoints across both worlds. Live progress-board update pending (HTTP 401).

### School wall clock
Modeled a 44 cm school clock with a slate rim, enamel dial and three fixed hands in Blender. One clock hangs above the classroom board, with no gameplay collider. Source: Art/SchoolClock/Blend. Preview: Docs/Previews/SchoolWallClock.png. Progress-board publication pending.

### Two-encounter prototype
Start in Classroom_Prototype. Read Reply in B for one Memory use per encounter. The first notebook crossing grants one affection point. Repair the wall, approach the stairs in B, then approach the central rooftop bench in B. A peaceful first encounter adds two trust points. Both values contribute to initial boss calm. Battle text is editable on the HallwayPlayer component in each scene (Talk Line / Memory Line). Authored lines remain pending.
F5 saves exploration to one local slot. Repair and wins autosave. Continue restores scene entry and progress, not exact position. Batch tests use a separate slot.
Blender sources are in Art/Echoes/Blend. Motion uses runtime transforms. CheckEchoDemo tested combat rules. EchoPlayCheck staged a repaired wall and unlocked memory, entered both fights, resolved them peacefully and reloaded rooftop progress. Full manual route, timing, art and live board update pending.

### Rooftop endings
The final boss outcome determines the ending. Calm dissolves the mask in warm light and returns exploration to A. Force scatters fragments over the dark roof and keeps the player in B. The rooftop Player > HallwayPlayer fields Peaceful Ending and Force Ending are blank for the writer. Talk Line and Memory Line are per-scene fields.
Both Blender rigs use weighted meshes and runtime bone motion. Each command has a synthesized sound and light response. See Docs/Previews/Echo*.png for Unity camera captures.
Unity Play Mode passed both boss outcomes and post-ending world reloads with staged puzzle completion. Separate movement checks passed the classroom-library round trip with notebook choices and the rooftop stair round trip in A. A timed human run including the repair minigame and listening review remain pending. The tracker showed the monster row complete. Combat, sound and publication updates still need confirmation after the browser session disconnected.

### Timed demo route
Unity Editor batch Play Mode, LibraryJourneyCheck.TimeDemo, 58.39 seconds from classroom spawn to the end of the peaceful rooftop sequence. The route walks without sprinting or teleportation, visits the library, collects five fragments, passes the rotation and placement handler, hits the three timing zones and resolves both encounters. A known route, automated aiming, direct puzzle coordinates and combat commands skip human search, reading and decision time. First-play duration remains unmeasured. Details in Docs/Previews/DemoTiming.txt.
A straight approach stopped at rooftop z=7.30 before the 3.6 m trigger. Increased the mask approach radius to 4.2 m and verified the same path. Progress board timing entry pending.

### Library memory chain and repeat timing
Use E on the gold cards at the ends of the library shelves, two per world. Hold M in the hall or library to review discoveries. Open the reading-table notebook and choose 3 after collecting all four. Match adjacent symbols from sun to moon. Backspace undoes a choice and Esc closes the puzzle. Completing the chain unlocks wall assembly and Memory even if the classroom reply was missed. Discovery and completion autosave.
LibraryJourneyCheck.TimeDemo completed the peaceful path in 66.72 and 66.78 seconds, including one rejected sequence. Baseline was 58.39 seconds. Automated input uses known targets and immediate choices, so this measures traversal and system time. First-time human play duration and the live tracker entry remain pending. See Docs/Previews/DemoTiming.txt and DemoTimingBeforeLibrary.txt.
