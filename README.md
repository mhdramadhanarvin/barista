# Barista game — 3D asset pack

Six batches built with [Sculta](../sculta) from the prompts in `PROMPTS.md`
(Master Prompt + one section per batch). Every batch is watertight
(`--strict`, exit 0) and lint-clean.

## How the project fits together

```
PROMPTS.md                    spec: part names, sizes, materials, motions (source of truth)
  │
  ▼
assets/<batch>.sculta         Sculta source, one file per batch (code + per-part comments)
assets/_palette.sculta        39 material macros, pasted verbatim into every batch
  │   ./build.sh
  ▼
public/<batch>.glb            one named GLB node per part  ──►  game engine (Three.js)
assets/<batch>_preview.png    quad render for visual review
assets/<batch>_blueprint.svg  3-view orthographic drawing
```

There is no game code here. This repo produces the 3D models the game loads.
[Sculta](../sculta) is a text-based CAD language: you write shapes as code, and
`sculta eval` turns them into meshes. Run `../sculta/target/release/sculta spec`
for the full language reference.

## Reading a .sculta file

Every batch file has the same layout:

1. **Header block.** Batch name, spec section, list of exported parts, X lanes and conventions.
2. **`units("mm")`** followed by the **material palette**. Don't edit the palette in a batch file (see Materials).
3. **One section per asset**, opened by `# === NAME (X offset = N mm) ===`.

Inside a section:

| syntax | meaning |
| --- | --- |
| `mug = ...` | named binding → exported as GLB node `mug` |
| `_body = ...` | leading `_` → helper shape, **not** exported |
| `a \| add(b)` / `\| cut(b)` | union / subtract (boolean ops) |
| `\| move(x, y, z)` | translate. Applied once, at the end, to the whole part |
| `M_walnut(shape)` | apply a palette material |
| `cyl(r, h, z0=Z)` | `z0=` puts the shape's **bottom** at Z; `at=(x,y,…)` sets the centre |
| `revolve([(r,z), …])` | spin a 2D profile around Z (cups, jugs, domes) |
| `[f(i) for i in range(n)]` | repeat a shape n times (ribs, holes, beans) |
| `# PIVOT: …` | how the engine should rig the part (see Conventions) |

An annotated example, the mug from `cups.sculta`:

```
# hollow body: one closed profile = outer wall UP, across the rim, inner wall DOWN, floor
_body = revolve([(0,0),(40,0),(42.5,3),(42.5,95),(38.5,95),(38.5,6),(0,6)], segs=64)
# D-handle: a tube along a curve; both ends sink 2mm into the wall so it fuses to the body
_h = tube(bezier([(40.5,0,78),(75,0,82),(75,0,22),(40.5,0,25)], segs=24), r=6)
# union, round the rim, give it a material, then move it to its X lane
mug = M_stoneware_matte(_body | add(_h) | bevel(top_rim, 1) | smooth(35)) | move(1154, 0, 0)
# liquid: separate part, 0.3mm inside the wall, so the engine can scale it to show fill level
mug_coffee = M_coffee_liquid(revolve([(0,6.3),(38.2,6.3),(38.2,94),(0,94)], segs=64)) | move(1154, 0, 0)
```

## Changing or adding an asset

1. Find the asset in `PROMPTS.md` §3. Use its part names **exactly**.
2. Pick a free X lane: the next offset after the last asset, keeping ≥50 mm of air. Add it to the file header's lane list and to the section banner.
3. Write the section:
   - build each sub-shape at the origin
   - union them, then cut bores
   - apply `M_*` materials
   - `move()` the whole part into its lane
   - add a `# PIVOT:` line above every exported part
4. Run `./build.sh <batch>`. It must print `OK`. A non-zero exit means a part is not watertight.
5. Run `../sculta/target/release/sculta lint --json --unit mm assets/<batch>.sculta`. It must report `clean`. Fix findings using the lint table below.
6. Open `assets/<batch>_preview.png` and check that it looks right. Lint can't see proportions or missing details.
7. Update the part table in this README (tris from `sculta eval --json --scene --unit mm`).

### Lint codes

| code | meaning | usual fix (rule #) |
| --- | --- | --- |
| `FLOATING_SHELL` | one part is made of 2+ disconnected pieces | overlap unions ≥0.5–1 mm (6); vent sealed cavities (3); make detail straddle the surface (4); move all sub-shapes together |
| `PART_INTERSECTION` | two named parts overlap in volume | leave 2–3 mm of air between parts (1); inset liquids from the wall (7) |
| `GRAZING_GAP` | two parts nearly touch (≈0.1–0.5 mm) | make them flush, or open the gap to 2–3 mm (1) |
| `THIN_WALL` | wall too thin for the part's size | 2–3 mm walls; author inner profile in the revolve (2) |
| `FlushContact` | faces touch exactly | fine, no action |

## Build

```bash
./build.sh              # all six batches
./build.sh cups         # one batch
SCULTA=/path/to/sculta ./build.sh   # override the binary
```

Per batch, `build.sh` runs:

```bash
sculta eval --strict --critique --scene \
  --out public/<b>.glb --render assets/<b>_preview.png \
  --view quad --draw assets/<b>_blueprint.svg assets/<b>.sculta
```

Outputs:

| file | what |
| --- | --- |
| `assets/<b>.sculta` | source (comments are the per-part documentation) |
| `public/<b>.glb` | GlTF: one named node per part, mm units, Z-up |
| `assets/<b>_preview.png` | quad render (front / right / top / iso) |
| `assets/<b>_blueprint.svg` | 3-view orthographic drawing |
| `/tmp/<b>_eval.log` | eval output (part count, watertightness) |

## Batches

| batch | file | parts | tris | notes |
| --- | --- | --- | --- | --- |
| bar | `bar.sculta` | 15 | 8,826 | counter, back shelf, stool, knockbox, tamp mat, menu board, pendant lamp, floor tile |
| tools | `tools.sculta` | 13 | 16,336 | kettle (hero), scale, hand grinder, thermometer, bar spoon, towel, timer |
| manual | `manual.sculta` | 35 | 26,882 | V60, phin, French press, AeroPress, moka pot (5 methods) |
| espresso | `espresso.sculta` | 27 | 24,188 | 2-group machine (hero), portafilter, tamper, distributor, milk pitcher, shot glass, grinder (hero) |
| cups | `cups.sculta` | 20 | 16,736 | demitasse, cappuccino, latte glass, iced glass, mug, takeaway, teaspoon |
| beans | `beans.sculta` | 15 | 11,764 | 4 bean variants, bag, jar (+lid, +beans), grounds, puck, filters, milk, sugar, condensed milk |

Layout: assets sit side by side along **+X** with ≥50 mm gaps. X offsets are
commented per asset. The engine re-centres each template on load (Sculta bakes
positions into vertices).

## Conventions

- **Units** mm, **Z-up**, front faces **−Y**, handles/convenience sides **+X**.
- **Named parts** = game objects; `_name` = helper/cutter, never exported.
- **Liquids / grounds / foam** are separate parts (`<cup>_coffee`, `_milk`,
  `_foam`, `_crema`, `_grounds`, `_puck`), modelled at full fill level.
- **Materials** come from `assets/_palette.sculta` — 39 `M_<name>(m)` macros
  whose `mat(...)` values are copied verbatim from the Master Prompt palette.
  Sculta has no import, so every batch pastes the same 39 lines: change a value
  in `_palette.sculta`, paste it into all 6 batches, then run the drift check in
  that file's header. Never invent a macro; where the spec allows a per-part
  override (chalkboard face, sugar cube) the values are written inline with a comment.
- **Every exported part** has a `# PIVOT:` comment directly above it:
  `# PIVOT: <point> AXIS: <axis> MOTION: <rotate|slide|lift> <range>` for movable parts,
  `# PIVOT: none (...)` for static ones. Liquids say `none (fill level ...)`.

## Part tables

Every part below reports `watertight=true` and `components=1` (one shell).

### bar

| part | tris | motion |
| --- | --- | --- |
| bar_counter | 2,024 | static |
| bar_backshelf | 252 | static |
| bar_drawer_1 | 74 | slide +Y 0–400 |
| bar_drawer_2 | 74 | slide +Y 0–400 |
| bar_sink | 128 | static (drop-in) |
| bar_faucet | 596 | rotate Y 0–60° |
| bar_faucet_lever | 12 | follows faucet |
| bar_drip_rinser | 1,652 | static |
| bar_stool | 1,906 | static |
| bar_knockbox | 228 | picked up |
| bar_tamp_mat | 160 | static |
| bar_menu_board | 12 | static |
| bar_pendant_lamp | 892 | hangs from z=0 at ceiling |
| bar_pendant_lamp_bulb | 352 | lifted to replace |
| bar_floor_tile | 464 | static |

The pendant lamp's origin is at the **top of the cable** (ceiling fixing);
everything hangs at z<0 per the batch spec.

### tools

| part | tris | motion |
| --- | --- | --- |
| kettle_body | 2,258 | static |
| kettle_lid | 798 | lift |
| kettle_handle | 756 | static |
| kettle_water | 632 | fill level |
| scale | 44 | static |
| scale_platform | 12 | static |
| scale_display | 776 | static |
| hand_grinder | 3,196 | static |
| hand_grinder_crank | 142 | rotate Z 360° |
| thermometer | 704 | static |
| bar_spoon | 5,036 | static |
| bar_towel | 1,656 | static |
| timer | 326 | static |

### manual

| part | tris | motion |
| --- | --- | --- |
| v60_cone | 2,928 | static |
| v60_filter | 466 | lift (swap paper) |
| v60_grounds | 478 | fill level |
| v60_server | 2,570 | static |
| v60_server_coffee | 188 | fill level |
| phin_plate | 406 | static |
| phin_chamber | 2,084 | lift |
| phin_press | 1,640 | slide Z 0–30 (gravity) |
| phin_lid | 574 | lift / flip to stand |
| phin_grounds | 188 | fill level |
| phin_cup | 576 | static |
| phin_cup_condensed | 192 | fill level |
| phin_cup_coffee | 192 | fill level |
| fp_carafe | 496 | static |
| fp_frame | 1,608 | static |
| fp_lid | 590 | lift 0–60 |
| fp_plunger | 5,436 | slide Z 0–140 |
| fp_grounds | 188 | fill level |
| fp_coffee | 256 | fill level |
| moka_base | 262 | static |
| moka_funnel | 254 | lift |
| moka_gasket | 384 | lift |
| moka_top | 306 | unscrew, Z |
| moka_lid | 628 | hinge, rotate Y 0–110° |
| moka_handle | 44 | follows base |
| moka_coffee | 112 | fill level |
| moka_water | 32 | fill level |
| aero_chamber | 1,692 | static |
| aero_plunger | 668 | slide Z |
| aero_seal | 188 | on plunger |
| aero_cap | 384 | twist/lift |
| aero_filter | 188 | swap paper |
| aero_funnel | 68 | lift |
| aero_paddle | 44 | static |
| aero_scoop | 572 | static |

The moka pot is modelled **exploded vertically** (base → funnel → gasket →
top → lid are lifted apart). A closed pot cannot be lint-clean because the
gasket threads into both chambers; exploded also reads better in the preview.

### espresso

| part | tris | motion |
| --- | --- | --- |
| esp_body | 3,438 | static |
| esp_lever_1 / _2 | 240 each | rotate Y 0–90° (brew) |
| esp_gauge | 1,196 | static |
| esp_gauge_needle_boiler | 12 | rotate Y ±120° |
| esp_gauge_needle_pump | 12 | rotate Y ±120° |
| esp_steam_wand | 850 | ball joint X/Z ±45° |
| esp_steam_knob | 896 | rotate Z 0–270° |
| esp_water_spout | 622 | static + knob |
| esp_drip_tray | 248 | slide −Y 0–200 |
| esp_feet | 640 | static |
| portafilter | 1,094 | rotate Z 0–45° into group |
| pf_basket | 3,266 | lift |
| pf_puck | 188 | knock out |
| tamper | 1,848 | picked up, presses Z |
| distributor | 238 | rotate Z 0–360° (level bed) |
| milk_pitcher | 1,086 | tilt to pour (X 0–40°) |
| milk_pitcher_milk | 384 | fill level |
| milk_pitcher_foam | 256 | fill level |
| shot_glass | 2,748 | static |
| shot_glass_coffee | 256 | fill level |
| shot_glass_crema | 256 | fill level |
| grinder_body | 162 | static |
| grinder_dial | 976 | rotate Z 0–360° |
| grinder_hopper | 1,510 | lift |
| grinder_beans | 1,294 | fill level |
| grinder_display | 232 | static |

`pf_puck` is the dry grounds cylinder; the engine reuses it as the tamped puck.

### cups

| part | tris | motion |
| --- | --- | --- |
| demitasse | 1,472 | static |
| demitasse_saucer | 636 | static |
| demitasse_coffee | 256 | fill level |
| demitasse_crema | 256 | fill level |
| cappuccino_cup | 2,900 | static |
| cappuccino_saucer | 636 | static |
| cappuccino_coffee | 384 | fill level |
| cappuccino_foam | 818 | fill level |
| latte_glass | 896 | static |
| latte_milk | 256 | fill level |
| latte_coffee | 256 | fill level |
| latte_foam | 384 | fill level |
| iced_glass | 896 | static |
| iced_glass_coffee | 256 | fill level |
| mug | 1,516 | static |
| mug_coffee | 256 | fill level |
| takeaway_cup | 2,940 | static |
| takeaway_lid | 470 | lift |
| takeaway_coffee | 256 | fill level |
| teaspoon | 996 | static |

### beans

| part | tris | motion |
| --- | --- | --- |
| coffee_bean_light / medium / dark / green | 398 each | instanced template |
| bean_bag | 1,200 | static |
| bean_jar | 512 | static |
| bean_jar_lid | 1,244 | lift 0–60 |
| bean_jar_beans | 188 + instanced beans | fill level |
| grounds_mound | 664 | picked up whole |
| espresso_puck | 156 | lift |
| filter_stack | 4,028 | peel one |
| milk_carton | 444 | static |
| sugar_cube | 44 | picked up |
| sugar_bowl | 320 | static |
| condensed_milk_can | 1,372 | rotate Z (ring-pull) |

`beans.sculta` also emits instanced beans (92 instances) via `inst(...)`; those
are geometry inside their group parts, not separate nodes.

## Rules learned while building (apply before editing)

These are the Sculta/lint constraints that shaped the geometry. Read before
you change anything.

1. **Separate named parts need 2–3 mm of air, not 0.5 mm.** A 0.5 mm gap is
   read as either `Intersecting` or `GRAZING_GAP`. Flush face-to-face
   (`min_distance = 0`) is reported as the benign `FlushContact`, but exact
   volume contact is not.
2. **`shell()` walls under ~3 mm read as `THIN_WALL`.** The lint proxy scales
   with *part size*, not absolute mm — a literal 0.8–1.5 mm wall on a large
   part fails. Use 2–3 mm and author the inner profile directly as the return
   leg of one closed revolve rather than calling `shell()`.
3. **A sealed interior cavity is reported as 2 disconnected shells**
   (`FLOATING_SHELL`). Bores must exit at an open face; lids over a cavity need
   a vent or a through-hole (see `grinder_hopper`).
4. **A sub-shape placed entirely inside a solid is an interior cavity**, also
   2 shells. Ribs, beans and bosses must *straddle* the surface they sit on.
5. **Union order matters**: union the flange/shape first, then cut the bore.
   Cutting first removes the material the later union needs to bond to.
6. **Overlap unions need ≥0.5–1 mm of volume.** Face contact only → two shells.
7. **Liquids** are inset 0.5–3 mm from the inner wall and offset from
   neighbouring liquid parts. Where the cavity is narrow (`moka_coffee`, around
   the central column) cut the part that would otherwise be engulfed.
8. **Instance rotations**: yaw only (0/90/180/270) keeps a cube's AABB and
   height predictable. Arbitrary tilt widens the AABB by 25·√3 and re-collides
   neighbours.
9. **Syntax gotchas**:
   - list comprehensions accept only `for i in range(n)` — no tuple unpacking,
     no literal-list iteration, and **no list indexing inside expressions**;
     write repeated literals, or call a `def` with scalar args.
   - no list concatenation; cut sequentially: `| cut(_a) | cut(_b)`.
   - `360/14` in an expression fails ("arithmetic: expected number") — write
     the decimal.
   - `at=` is the **centre** in x/y for `box`/`cyl`, but `z0=` anchors the
     bottom; for `axis=z` cylinders and `revolve`, `at.z` is ignored.
   - `extrude2d(pts, z0=, z1=)` — not `(pts, z0, height)`.
   - material macros are called `M_name(shape)`, not `| M_name()`.
   - `pipe(ro, ri, h)` is a true open ring; `thread(r0, r1, pitch, turns)` is
     only 10 mm tall; `gear()` is unusable at small sizes.

## Engine hand-off

- Load each `public/<batch>.glb` with `GLTFLoader`; each named mesh is a
  template — `.clone()` to spawn.
- Sculta bakes positions into vertices: **re-centre each template on load**.
- Set `scene.environment` (e.g. `RoomEnvironment`) — without it the metallic
  materials render black.
- Fill levels: scale `*_coffee` / `*_milk` / `*_foam` / `*_water` parts on Y
  from their base; they are modelled at full fill.
- Pivot comments are the authority for joints: build a `THREE.Object3D` pivot
  at the stated point/axis and parent the mesh to it.
