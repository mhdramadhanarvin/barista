# Authoring guide

How to read, change and add Sculta assets in this pack. Spec: [SPEC.md](SPEC.md) · built parts: [PARTS.md](PARTS.md).

- [Reading a .sculta file](#reading-a-sculta-file)
- [Changing or adding an asset](#changing-or-adding-an-asset)
- [Authoring rules](#authoring-rules)
- [Rules learned while building](#rules-learned-while-building)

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
| `# PIVOT: …` | how the engine should rig the part (see [Part splitting](#authoring-rules)) |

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

1. Find the asset in [SPEC.md](SPEC.md). Use its part names **exactly**.
2. Pick a free X lane: the next offset after the last asset, keeping ≥50 mm of air. Add it to the file header's lane list and to the section banner.
3. Write the section:
   - build each sub-shape at the origin
   - union them, then cut bores
   - apply `M_*` materials
   - `move()` the whole part into its lane
   - add a `# PIVOT:` line above every exported part
4. Run `./build.sh <batch>`. It must print `OK`. A non-zero exit means a part is not watertight.
5. Run `../sculta/target/release/sculta lint --json --unit mm assets/<batch>.sculta`. It must report `clean`. Fix findings using the lint codes table below.
6. Run `./preview.sh <batch>` and open `viewer.html` (also worth a look: `assets/<batch>_preview.png`). Orbit the part, hide the liquid/foam to see inside a vessel, and compare against [SPEC.md](SPEC.md). Lint can't see proportions or missing details.
7. Update the part table in [PARTS.md](PARTS.md) (tris from `sculta eval --json --scene --unit mm`).

### Lint codes

| code | meaning | usual fix ([rule #](#rules-learned-while-building)) |
| --- | --- | --- |
| `FLOATING_SHELL` | one part is made of 2+ disconnected pieces | overlap unions ≥0.5–1 mm (6); vent sealed cavities (3); make detail straddle the surface (4); move all sub-shapes together |
| `PART_INTERSECTION` | two named parts overlap in volume | leave 2–3 mm of air between parts (1); inset liquids from the wall (7) |
| `GRAZING_GAP` | two parts nearly touch (≈0.1–0.5 mm) | make them flush, or open the gap to 2–3 mm (1) |
| `THIN_WALL` | wall too thin for the part's size | 2–3 mm walls; author inner profile in the revolve (2) |
| `FlushContact` | faces touch exactly | fine, no action |

## Authoring rules

The original Master Prompt; applies to every batch. Where hard-won practice tightened a number, it is marked **practice:**. Follow practice, because that is what keeps lint clean.

**Tooling**
- Use the `sculta` skill before writing geometry, and follow its workflow.
- Build everything in Sculta. Never use Blender or Three.js geometry code.
- Run `sculta spec` first. Load extra topics as needed:
  - `--topic curves`: sweeps, bezier spouts and handles
  - `--topic uv`: unwrap, vcolor
  - `--topic scene`: group, inst
  - `--topic deform`
- If the Sculta MCP server is connected, prefer its `eval` with `strict=true, scene=true, view="quad"`. Otherwise use `./build.sh` (repo root).
- Work in batches of 1–2 evals per asset:
  - keep shared dimensions in scalars
  - use `def` macros for repeated parts
  - use `[... for i in range(n)]` for ribs, holes, beans and screws
  - run `tx checkpoint` before risky booleans, and `rollback` if strict fails
- **Self-review loop:** open the preview PNG after every render and compare it to the real object. Fix proportions, gaps, missing details and colours, then re-render. Stop only when it reads as the real object from counter distance, not at the first watertight result. Check dimensions on the blueprint SVG.

**Coordinates and scale**
- Every file starts with `units("mm")` and uses real-world dimensions.
- Z is up. GLB export converts to Y-up metres.
- An asset's origin is the bottom-centre of its footprint, resting on z=0. Exception: `bar_pendant_lamp`, whose origin is the top of the cable.
- Fronts face −Y, toward the customer. Handles point +X unless stated.
- Assets in one file sit side by side along X with ≥50 mm gaps. Comment each X offset, since the engine re-centres on load.

**Geometry**
- Every exported part is watertight: `--strict` passes. Lint shows no `FLOATING_SHELL`, `THIN_WALL` or `PART_INTERSECTION`, and also no `GRAZING_GAP`.
- Wall thickness:
  - Spec minimum is 0.8 mm, paper included.
  - **practice:** use 2–3 mm, because the `THIN_WALL` threshold scales with part size.
- Nested parts (filter in dripper, liquid in cup, basket in portafilter):
  - Spec clearance is 0.3–0.5 mm; check it with `clearance(a, b)`.
  - **practice:** either exact flush contact or 2–3 mm of air. About 0.1–0.5 mm reads as `GRAZING_GAP`.
- Ribs and fins on a cone or curved wall follow the profile angle and overlap about 0.5 mm into the wall. They must never float, poke out, or be buried fully inside.
- Joined shapes overlap: spec says about 0.5 mm, **practice:** 0.5–1 mm of volume. Never let faces merely touch. Cutters overshoot by ≥1 mm.
- Shape choices:
  - Round vessels: `revolve` with segs 48–64. Hollow ones use `shell(t, open_top=true)` or, preferred, an inner+outer revolve profile.
  - Screw joints: `thread`.
  - Handles, spouts, wands and wires: `tube`, `arc_tube` or `sweep`.
- Edges:
  - Soft edges: `bevel` before `shell`, `subsurf(1)` on organic shapes, then `smooth(35)`.
  - Machined parts: keep edges crisp, with `bevel(sharp, 0.5–1mm)`.
- `text3d` only for tiny generic engravings. No real brand names.
- Poly budget: small tools 2–8k tris, vessels 5–15k, heroes (espresso machine, grinder) up to 30k.

**Part splitting (gameplay)**
- Name parts `<asset>_<part>` in snake_case. A leading `_name` marks a helper or cutter and is not exported.
- Anything the player picks up, opens, presses, twists, fills or swaps is its own named part. Examples: lids, plungers, filter papers, portafilter, basket, tamper, phin press, cups.
- Static decoration is merged into its parent part.
- Liquids, grounds and foam are separate thin parts, modelled at full fill; the engine scales Z for the fill amount. The surface sits 1 mm below the rim and is inset from the inner wall (spec 0.3 mm).
- Every exported part gets a `# PIVOT:` line directly above it:
  `# PIVOT: <point> AXIS: <axis> MOTION: <rotate|slide|lift> <range>` for movable parts,
  `# PIVOT: none (...)` for static ones, `none (fill level ...)` for liquids.

**Materials and finish**
- Use only the 57 palette macros in `../assets/_palette.sculta`. Never invent values. Multi-material parts use `mat(..., faces=<selector>)` with palette values.
- Sculta has no import, so each batch pastes the same 57 lines. To change a value, edit `_palette.sculta`, paste it into every batch, then run the drift check in that file's header.
- Where the spec allows a per-part override (chalkboard face, sugar cube), write the values inline with a comment.
- Palette usage hints:
  - `aluminium_cast`: moka pot
  - `plastic_clear`: AeroPress
  - `paint_cream`: machine body accent
  - `bean_dark`: oily sheen
  - `leaf_green` / `leaf_dark`: plant foliage (`bean_green` is for green coffee beans)
  - `leather_brown`, `velvet_green`, `rattan`: upholstery and woven seats
  - `brick`, `concrete`: room-kit walls, floors and planters
  - `paint_charcoal`: powder-coated steel frames, track lights, wire racks
  - `acrylic_white`: printed acrylic signage (QRIS)
  - `plastic_red` / `plastic_yellow` / `plastic_green` / `plastic_blue`: QRIS red, EDC cancel/clear/OK keys; game pieces and printed game graphics (`plastic_blue` stays flat, like the other coloured plastics)
  - `card_white`: coated card stock (playing cards, game boxes)
  - `paper_page`: book page blocks
  - `cloth_burgundy` / `cloth_navy` / `cloth_mustard`: book cloth covers
- On large or hero parts, apply an AO pass: `vcolor(color=(1,1,1), sun=(0.3,-0.5,0.8), ambient=0.45, ao=0.35, multiply=true)`.
- Wood, marble, the counter and paper bags get `unwrap` UVs, since textures are added later in the engine.
- Curved surfaces get `smooth(35)`. Machined or flat parts get `flat()` where crisp looks better.

**Deliverables per batch**
- `assets/<b>.sculta`: section per asset, X offsets, PIVOT comments.
- Generated outputs: `.glb`, preview PNG and blueprint SVG.
- In the reply: a part table (`| part | movable? | pivot/axis | material | tris |`) plus the build and lint result.
- Don't ask the user about dimensions unless one is genuinely impossible. Pick realistic values and state them.

## Rules learned while building

Apply these before editing; they are the Sculta/lint constraints that shaped the geometry.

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
   - a `cyl()` with no `z0=` is centred on `at.z`, not anchored at its bottom.
10. **Material macros re-mat everything they wrap.** `M_walnut(_base | add(M_chrome(_dome)))`
    turns the dome walnut. Put each macro only on an un-materialed sub-shape, then
    `add`: `M_walnut(_base) | add(M_chrome(_dome))`.
11. **Rotating a box swings its edges.** Tilting a wide panel by θ about X moves its
    bottom edge by `h/2·sin θ`; a thin post it should rest on misses → `FLOATING_SHELL`.
    Widen the support (or compute the offset) instead of eyeballing.
12. **A separate door/lid/glass part goes in its parent's lane**, in front of or inside it with
    2–3 mm air, not in its own lane, so the pair reads as one object in the preview.
13. **Splayed `tube()` legs dip below the floor** by `r·sin(splay)` because the end cap tilts
    (`bar_stool` sits at z=−1.6). On steep splays end the tube a few mm above z=0 and add a flush
    foot-pad `cyl(..., z0=0)` (`table_bistro_marble`).
14. **A box through an oval opening pokes out at its corners** whenever `(w/a)² + (h/b)² > 1`
    (half-extents w,h vs semi-axes a,b), even if each axis looks clear. Use a smaller concentric
    oval (`cyl(...) | scale(rx, ry, 1)`) instead (tissue tufts).
15. **A solid plug spanning a wide opening re-seals the cavity** (`FLOATING_SHELL`, rule 3 via a
    union). Bridge a wide neck with a ring that straddles the rim plus one spoke, leaving the
    centre open (`pendant_globe`).
16. **Open-both-ends tapered tubes:** a literal 4-point `revolve` ring profile can report
    `self-intersecting surface`. Cut a `cone()` with a wider *and* taller cutter cone instead
    (`spot_recessed` baffle).
17. **`subsurf` after a boolean shrinks the mesh** and can pull it out of a tight (≈5 mm) union
    overlap → `FLOATING_SHELL`. Subsurf before the overlap-dependent union, or use `smooth()` only
    (`chair_shell`).
18. **`rot()` turns about the world origin**, not the shape's centre: keep a rotated sub-shape's
    attachment point near the rotation axis or it swings off its support (fiddle leaves). A `def`
    body must start on the same line as `=`.
19. **Flush contact against a `cut()` face can read as `Intersecting`**, not `FlushContact`. Between
    separate parts prefer 2–3 mm air (rule 1) when one side is a boolean-cut face.
20. **Running-bond relief (bricks, tiles):** build each course as one batch-placed box, then
    `intersect()` the whole list with the module box once so end units clip to half-units. Keep
    every unit's centre within `half_module + half_unit` of the module centre or it clips to an
    empty mesh (`wall_brick`).
21. **Radial slot cuts widen toward the axis** (`atan(half_width / distance)`); several slots can
    meet near the centre and sever a disc into wedges. Keep a solid hub (`plant_monstera`).
