# Barista Game — 3D Asset Prompt Pack (Sculta)

How to use:
1. New Claude Code session in `barista-game/`.
2. Paste **Master Prompt** (section 1) once.
3. Paste one **Asset Prompt** (section 3) per batch. Review the preview PNG. Fix with the **Revision Prompt** (section 4).
4. Order: Bar → Tools → Manual brew → Espresso → Serveware → Beans & consumables.

---

## 1. Master Prompt (paste first, every session)

```text
You are a 3D asset artist for a stylized-realistic coffee-shop barista game.

TOOLING — MANDATORY
- Use the `sculta` skill. Invoke it with the Skill tool BEFORE writing any geometry, and follow its workflow.
- Build every object with Sculta (Sculta-Pipe). Do NOT use Blender, Three.js geometry code, or any other modeler.
- Before writing code, run `sculta spec` (binary: ../sculta/target/release/sculta, or `npx -y sculta-3d`).
  Load extra topics when needed: `sculta spec --topic curves` (sweeps, bezier spouts/handles),
  `--topic uv` (unwrap, vcolor), `--topic scene` (group, inst), `--topic deform`.
- Prefer the Sculta MCP server if connected: `eval` with strict=true, scene=true,
  out=["assets/<batch>_preview.png","public/<batch>.glb"], view="quad". Otherwise use the CLI:
  ../sculta/target/release/sculta eval --strict --critique --scene \
    --out public/<batch>.glb --render assets/<batch>_preview.png --view quad \
    --draw assets/<batch>_blueprint.svg assets/<batch>.sculta
- Work like the skill says: batch each asset into 1–2 eval calls; shared dimensions as scalars;
  `def` macros for repeated parts; comprehensions `[... for i in range(n)]` for ribs, holes, beans, screws.
  `tx checkpoint` before risky booleans, `rollback` if strict fails. Run `inspect lint=true`
  (or `sculta lint --json`) for craftsmanship lint + contact graph. Use the blueprint SVG to check dimensions.
- SELF-REVIEW LOOP: after each render, open the PNG and look at it. Compare against the real object.
  Fix proportions, gaps, missing details, wrong colors. Re-render. Do not stop at the first watertight result.
  Stop only when it reads as the real object at a glance from counter distance.

COORDINATES & SCALE
- `units("mm")` at top of every file. Real-world dimensions (given in each asset prompt).
- Z-up. Glb export converts to Y-up metres automatically.
- Each asset's origin = bottom-centre of its footprint; it rests on z=0 so the engine drops it on the counter.
- Front of every object faces -Y (toward the player/customer side). Handles point +X unless stated.
- Lay out multiple assets in one file side by side along X with 50 mm gaps, so the preview shows all of them.
  Note each asset's X offset in a comment (engine re-centres on load).

GEOMETRY RULES
- Every exported part watertight: WT=ok NM=0. `--strict` must pass.
- Lint must be clean of: FLOATING_SHELL (every handle/rib/foot overlaps its body), THIN_WALL
  (min wall 0.8 mm, paper/filters included), PART_INTERSECTION (nested parts like filter-in-dripper,
  liquid-in-cup, basket-in-portafilter keep 0.3–0.5 mm clearance; check with clearance(a, b)).
- Ribs/fins on a cone or curved wall: place them ON that surface (follow the profile angle) and
  overlap 0.5 mm into the wall — never float or poke through the outside.
- Overlap joined shapes ~0.5 mm; never let faces just touch. Cutters overshoot by ≥1 mm.
- `_name` = helper/cutter, not exported. Named parts = game objects.
- Round vessels: `revolve` profile (smooth, segs=48–64). Hollow: `shell(t, open_top=true)` or revolve an
  inner+outer profile directly. Screw joints: `thread`. Handles/spouts/wands/wires: `tube` / `arc_tube` /
  sweep. Soft edges: `bevel(...)` before `shell`, `subsurf(1)` on organic shapes, then `smooth(35)`.
  Hard machined parts: keep crisp edges + `bevel(sharp, 0.5–1mm)`.
- `text3d` only for tiny engravings/logos (keep generic, no real brand names).
- Poly budget: small tools 2–8k tris, vessels 5–15k, hero items (espresso machine, grinder) up to 30k.

PART SPLITTING (gameplay needs this)
- Naming: `<asset>_<part>`, snake_case (e.g. `moka_base`, `moka_funnel`, `moka_top`).
- ANY part the player picks up, opens, presses, twists, fills or swaps = its own named part
  (lids, plungers, filter papers, portafilter, basket, tamper, phin press, kettle lid, cups).
- Static decoration on the same object = merged into its parent part.
- Liquids/grounds/foam = separate thin parts inside vessels (`<asset>_liquid`, `<asset>_grounds`),
  modeled at FULL fill level; engine scales Z for fill amount. Liquid top surface 1 mm below rim,
  0.3 mm inset from inner wall (no z-fighting).
- For every movable part, add a comment: `# PIVOT: <point> AXIS: <axis> MOTION: <rotate|slide|lift> <range>`.

MATERIAL PALETTE — use EXACTLY these so all assets match (define with mat(...)):
| Name              | mat(...) values |
|-------------------|-----------------|
| steel_polished    | color=(0.86,0.87,0.89), metallic=1, roughness=0.18 |
| steel_brushed     | color=(0.78,0.79,0.80), metallic=1, roughness=0.38 |
| aluminium_cast    | color=(0.72,0.73,0.74), metallic=1, roughness=0.5   (moka pot) |
| chrome            | color=(0.95,0.95,0.97), metallic=1, roughness=0.06 |
| copper            | color=(0.85,0.50,0.32), metallic=1, roughness=0.3 |
| brass             | color=(0.84,0.68,0.36), metallic=1, roughness=0.3 |
| plastic_black     | color=(0.06,0.06,0.07), roughness=0.55 |
| plastic_clear     | color=(0.85,0.88,0.90), alpha=0.45, transmission=0.6, roughness=0.15  (AeroPress) |
| bakelite          | color=(0.05,0.045,0.04), roughness=0.35 |
| rubber            | color=(0.08,0.08,0.08), roughness=0.9 |
| silicone_grey     | color=(0.35,0.36,0.38), roughness=0.8 |
| glass             | color=(0.92,0.96,0.98), alpha=0.25, transmission=0.9, ior=1.5, roughness=0.04 |
| ceramic_white     | color=(0.95,0.94,0.91), roughness=0.22 |
| ceramic_glaze_ink | color=(0.12,0.16,0.22), roughness=0.25 |
| stoneware_matte   | color=(0.62,0.58,0.52), roughness=0.85 |
| walnut            | color=(0.36,0.22,0.13), roughness=0.6 |
| oak               | color=(0.72,0.55,0.36), roughness=0.65 |
| marble            | color=(0.92,0.91,0.89), roughness=0.3 |
| tile_terracotta   | color=(0.72,0.42,0.30), roughness=0.85 |
| paint_cream       | color=(0.93,0.89,0.80), roughness=0.5   (machine body accent) |
| paint_sage        | color=(0.52,0.60,0.52), roughness=0.5 |
| paper_filter      | color=(0.97,0.96,0.92), roughness=0.95, double_sided=true |
| paper_kraft       | color=(0.70,0.55,0.38), roughness=0.95 |
| cloth_linen       | color=(0.85,0.82,0.75), roughness=1.0 |
| bean_light        | color=(0.55,0.36,0.20), roughness=0.55 |
| bean_medium       | color=(0.36,0.22,0.12), roughness=0.45 |
| bean_dark         | color=(0.17,0.10,0.06), roughness=0.3   (oily sheen) |
| bean_green        | color=(0.62,0.66,0.48), roughness=0.7 |
| grounds           | color=(0.24,0.15,0.09), roughness=0.95 |
| coffee_liquid     | color=(0.16,0.08,0.03), alpha=0.92, roughness=0.05 |
| crema             | color=(0.70,0.47,0.25), roughness=0.4 |
| milk              | color=(0.98,0.97,0.94), roughness=0.3 |
| milk_foam         | color=(0.99,0.98,0.95), roughness=0.75 |
| condensed_milk    | color=(0.97,0.92,0.78), alpha=0.95, roughness=0.2 |
| water             | color=(0.85,0.93,0.98), alpha=0.3, transmission=0.8, ior=1.33, roughness=0.02 |
| ice               | color=(0.92,0.97,1.0), alpha=0.5, transmission=0.7, ior=1.31, roughness=0.12 |
| screen_glow       | color=(0.05,0.05,0.05), emissive=(0.95,0.55,0.15), emissive_strength=2 |
| led_green         | color=(0.1,0.3,0.1), emissive=(0.2,1.0,0.3), emissive_strength=2 |
| lamp_glow         | color=(1.0,0.9,0.7), emissive=(1.0,0.82,0.55), emissive_strength=3 |
Multi-material parts: use `mat(..., faces=<selector>)` (e.g. rubber grip band, painted panel).

FINISH
- Large/hero parts: AO pass `vcolor(color=(1,1,1), sun=(0.3,-0.5,0.8), ambient=0.45, ao=0.35, multiply=true)`.
- Wood, marble, counter, paper bags: `unwrap` UVs (textures added later in engine).
- Curved surfaces `smooth(35)`; machined/flat parts `flat()` where crisp looks better.

OUTPUT FOR EACH BATCH
1. `assets/<batch>.sculta` (commented: section per asset, PIVOT comments, X offsets).
2. `public/<batch>.glb`, `assets/<batch>_preview.png`, `assets/<batch>_blueprint.svg`.
3. A part table in your reply: | part | movable? | pivot/axis | material | tris |.
4. Final eval log line per part showing WT=ok NM=0.
Ask me nothing unless a dimension is genuinely impossible; pick realistic values and state them.
```

---

## 2. Scale reference (real objects, mm)

Counter height 900, counter depth 650. Mug ~85 Ø × 95. Use these to sanity-check proportions in the blueprint.

---

## 3. Asset Prompts

### 3.1 Bar area — `bar`

```text
Use the `sculta` skill. Follow the Master Prompt. Batch name: bar.

Build the barista bar area (stylized-realistic, warm modern café):

1. bar_counter — main working counter, 2400 W × 650 D × 900 H.
   - Top: walnut slab 40 mm thick, 20 mm overhang front, edge bevel 3 mm. unwrap UVs.
   - Body: front panel paint_sage with vertical fluted slats (radial-free: array of 24 half-round
     ribs, 30 mm pitch) on the customer side (-Y). Recessed 80 mm toe-kick, plastic_black.
   - Barista side (+Y): 2 drawers + 1 open shelf cut-ins (drawer fronts are separate parts
     bar_drawer_1, bar_drawer_2, oak, with steel_brushed bar handles). PIVOT: slide +Y 0–400.
   - Integrated sink at right end: bar_sink basin 400×350×200 steel_brushed, shell 1.5 mm, drain hole.
   - bar_faucet: gooseneck tube (arc_tube) chrome, lever handle separate part bar_faucet_lever
     (PIVOT: base, AXIS: Y, rotate 0–60°).
   - bar_drip_rinser: round cup rinser 120 Ø steel_polished with 6 radial nozzle bumps.
2. bar_backshelf — wall shelf unit 2000 W × 300 D × 1200 H, oak, 3 shelves, steel_brushed brackets.
3. bar_knockbox — 180×120×110, plastic_black body, rubber bar across top (Ø25) — portafilter knocks here.
4. bar_tamp_mat — 200×150×12 silicone_grey with a raised corner lip + a round recess 60 Ø.
5. bar_menu_board — 900×600×25 frame walnut, chalkboard face plastic_black roughness 0.95 (no text).
6. bar_pendant_lamp — dome shade 300 Ø copper (shell 1 mm, open bottom), bulb sphere 60 Ø lamp_glow,
   cable tube 2 mm Ø × 800 up. Origin at the TOP of the cable (exception: hangs from ceiling).
7. bar_floor_tile — 1000×1000×10 tile_terracotta with 4×4 grout grooves 3 mm (tileable floor piece).
8. bar_stool — 750 H, round oak seat 360 Ø × 35, 4 steel_brushed legs splayed 8°, foot ring torus.

Details that must be visible: walnut grain-ready UVs, fluted front, sink drain, faucet curve,
knock-bar rubber. AO pass on counter, shelf, stool.
```

### 3.2 Shared tools — `tools`

```text
Use the `sculta` skill. Follow the Master Prompt. Batch name: tools.

1. Gooseneck kettle (pour-over kettle, 1.0 L):
   - kettle_body: revolve profile, base Ø 150, shoulder Ø 140, top opening Ø 85, H 130,
     steel_brushed, shell 1 mm. Slight rounded base (bevel 6 mm).
   - Spout: gooseneck as sweep/tube Ø 9 → Ø 6 taper, exits body low (z=20), S-curve rising to
     z=150, tip 230 mm from centre, pointing down ~30°. Merge into kettle_body (overlap 1 mm).
   - kettle_handle: C-shaped loop on +X (spout exits on -X), walnut, Ø 18 grip, steel joints.
   - kettle_lid: separate. Dome Ø 88, knob Ø 25 walnut. PIVOT: centre, MOTION: lift.
   - kettle_thermo: small dial Ø 30 on lid top, steel ring + white face (ceramic_white), merged in lid.
   - kettle_water: water liquid insert, full level z=110.
2. scale — digital coffee scale 160×130×25: plastic_black body, bevel 4 mm.
   - scale_platform: separate top plate 150×120×4 steel_brushed (where vessels sit). top at z=29.
   - scale_display: inset 60×18 screen on -Y face, screen_glow; two round buttons rubber.
3. hand_grinder — cylinder Ø 50 × 180, steel_brushed with knurled band (array of thin ribs) and
   lower catch cup threaded (thread). hand_grinder_crank: separate arm 150 long, oak knob.
   PIVOT: top centre AXIS: Z rotate 360°.
4. thermometer — probe 3 Ø × 130 steel_polished + dial head Ø 45 with ceramic_white face, clip.
5. bar_spoon — 280 long, twisted handle (thread-like helix, chrome), small bowl 20×12.
6. bar_towel — folded towel 300×200×25, cloth_linen, subsurf(1) for soft folds, slight sag.
7. timer — 70×70×25 plastic_black, screen_glow display, one rubber button.

Kettle is the hero: gooseneck curve must read clearly in the side view.
```

### 3.3 Manual brew — `manual`

```text
Use the `sculta` skill. Follow the Master Prompt. Batch name: manual.

1. V60 dripper (size 02):
   - v60_cone: ceramic_white. Cone 60° inner angle, top inner Ø 116, outer top Ø 120,
     height (cone) 82, wall 4 mm, ONE large outlet hole Ø 20 at bottom.
     Inside: 12 spiral ribs (comprehension, each a thin tube/box rotated + twisted 20°,
     1.5 mm high) running from base to 15 mm below rim. Use radial/array.
   - Base flange: ring Ø 115 × 6 thick with 3 slots underneath; single side handle on +X
     (rounded loop, 50 long).
   - v60_filter: separate. Paper cone, paper_filter, wall 0.8 mm, 0.5 mm clearance from cone,
     sits inside cone, top edge 8 mm above rim, with seam strip on one side. PIVOT: lift.
   - v60_grounds: grounds bed inside filter, cone segment 25 mm deep, slight dome.
   - v60_server: glass carafe 600 ml, Ø 100 base, H 130, spout notch on -X, glass, shell 2 mm,
     plastic_black lid ring + handle on +X. v60_server_coffee liquid insert.
2. Vietnamese phin filter (6 oz, steel_polished):
   - phin_plate: flat disc Ø 100 × 1.2 with 4 shallow grip notches, centre hole Ø 50.
   - phin_chamber: cylinder Ø 64 × 55, shell 0.8, base perforated: ~45 holes Ø 1.2 in rings
     (comprehension). Chamber is a separate part from the plate (sits in its centre hole, 2 mm lip).
   - phin_press: gravity insert disc Ø 60, perforated (~30 holes), centre post 25 tall with knob.
     PIVOT: centre AXIS: Z MOTION: slide down 0–30.
   - phin_lid: Ø 68 cap with knob, flips to be a stand (comment on that).
   - phin_grounds: grounds disc inside chamber.
   - phin_cup: short glass 200 ml, Ø 75 × 90, slightly tapered, glass;
     phin_cup_condensed: condensed_milk layer 15 mm at bottom;
     phin_cup_coffee: coffee_liquid layer above it (separate so engine can show the two-layer look).
3. French press (8 cup / 1 L):
   - fp_carafe: glass cylinder Ø 100 × 170, shell 2.5 mm, pour lip notch on -X.
   - fp_frame: steel_polished cage: base ring with 4 small feet, 2 vertical straps, top band,
     handle loop on +X (tube Ø 14, ergonomic C-curve). Merge cage + handle.
   - fp_lid: steel_polished dome lid Ø 104 with spout slot aligned to -X.
   - fp_plunger: separate: rod Ø 5 × 230 + knob sphere Ø 28 on top + mesh filter disc
     Ø 96 × 3 at bottom (mesh look: inset/cut fine concentric grooves + spring rim torus).
     PIVOT: rod axis Z MOTION: slide down 0–140 (rod passes through lid).
   - fp_grounds, fp_coffee: liquid + grounds inserts.
4. AeroPress:
   - aero_chamber: plastic_clear tube Ø 63 outer × 130, shell 2, hex-ish flange at top
     (6 lobes, 100 across), raised volume numbers 1–4 as tiny text3d ribs on -Y, thread at bottom.
   - aero_plunger: plastic_clear tube Ø 57 × 140 with flared top Ø 75; aero_seal: rubber
     piston Ø 59 × 12 at bottom (separate). PIVOT: Z slide 0–110.
   - aero_cap: plastic_black filter cap Ø 66 × 12, grid of holes (comprehension), inner thread.
     PIVOT: twist AXIS Z 0–90°.
   - aero_filter: paper disc Ø 63 × 0.8 (paper_filter).
   - aero_paddle (plastic_black 190 long flat stirrer), aero_funnel (hex funnel), aero_scoop.
5. Moka pot (3 cup, aluminium_cast, the classic 8-sided shape):
   - moka_base: octagonal (segs=8 revolve / extrude2d octagon) waisted profile: bottom Ø 95,
     waist Ø 80 at z=45, top Ø 90 at z=75, shell 2. Brass safety valve on -X side (Ø 10 nub).
     External thread ring at top (thread).
   - moka_funnel: separate basket Ø 62 × 20 + stem tube Ø 10 × 55 down; perforated bottom
     (~40 holes). PIVOT: lift.
   - moka_gasket: rubber ring Ø 66/Ø 52 × 3, + perforated steel filter plate merged.
   - moka_top: upper chamber mirrored octagon (bottom Ø 90 → waist → top Ø 85 at h 85),
     internal central column Ø 12 rising 55; pointed pour spout on -X; thread inside bottom.
     PIVOT: unscrew AXIS Z.
   - moka_lid: octagonal lid with bakelite finial knob, hinged on +X. PIVOT: hinge at +X rim,
     AXIS: Y, rotate 0–110°.
   - moka_handle: bakelite angular handle on +X, 70 long, attached under lid hinge.
   - moka_coffee: liquid insert in top chamber (starts empty in game → engine scales from 0).
   - moka_water: water insert in base, up to valve level.

Hero focus: V60 spiral ribs, phin perforations, French press cage, moka octagon facets.
```

### 3.4 Espresso — `espresso`

```text
Use the `sculta` skill. Follow the Master Prompt. Batch name: espresso.

1. Espresso machine (2-group, commercial-style, hero asset, ~30k tris):
   - esp_body: 760 W × 560 D × 480 H. steel_polished frame, side panels paint_cream,
     bevel(vertical, 12). Top = cup warmer tray with grill (array of slots) + 30 mm steel rail.
   - Front (-Y): two group heads at x=±180, z=300: chrome cylinder Ø 70 × 60 with
     dispersion screen recess (steel_brushed) and 2 lugs (bayonet ears) inside; small grouphead
     cap dome above each.
   - esp_lever_1 / esp_lever_2: paddle brew levers above each group, walnut paddle 60 long.
     PIVOT: lever base AXIS: Y rotate 0–90°.
   - esp_gauge: twin pressure gauges centred top-front, Ø 60, chrome bezel, ceramic_white face,
     needle plastic_black (needle = separate esp_gauge_needle_boiler / esp_gauge_needle_pump,
     PIVOT: gauge centre AXIS: Y rotate -120..+120°).
   - esp_steam_wand: separate part, right side: articulated tube Ø 10 chrome, ball joint,
     angled down 300 long, 4-hole tip. PIVOT: ball joint, rotate around X/Z ±45°.
     esp_steam_knob: walnut knob above it (PIVOT: rotate Z 0–270°).
   - esp_water_spout: left side hot-water spout + knob.
   - esp_drip_tray: separate 640×200×30 steel_brushed with slotted grill (array of slots).
     PIVOT: slide -Y 0–200.
   - esp_feet: 4 adjustable feet Ø 40 × 60 (chrome), merged.
   - Power LED (led_green) and small logo plate (text3d, generic name like "BARISTA").
2. portafilter (double, 58 mm):
   - pf_handle: walnut handle 110 long, Ø 30 grip, angled 10° down, steel collar.
   - pf_body: steel_polished cup Ø 70 × 25 with 2 bayonet ears, double spout underneath
     (Y-shaped split spout). Handle + body = one part `portafilter`.
     PIVOT: centre of basket AXIS: Z, lock rotation 0–45° into group.
   - pf_basket: separate, steel_brushed Ø 58 inner × 25, perforated bottom (~80 holes in rings).
   - pf_puck: grounds cylinder Ø 58 × 18 (dry) — engine reuses for tamped puck.
3. tamper: 58.5 mm steel_polished flat base × 15 + walnut handle 90 tall, waisted, rounded top.
4. distributor: OCD-style leveler Ø 58 × 30, steel_brushed, 3 angled paddles underneath.
5. milk_pitcher: 600 ml, Ø 80 base tapering to Ø 70 top, H 115, steel_brushed, sharp pointed spout
   (pinch the profile on -X), handle loop on +X. milk_pitcher_milk + milk_pitcher_foam inserts.
6. shot_glass: 60 ml, Ø 50 × 70, glass, thick base 8 mm, 2 measurement ring lines.
   shot_glass_coffee + shot_glass_crema inserts.
7. esp_grinder (hero):
   - grinder_body: 200 W × 320 D × 420 H, plastic_black body + steel_brushed front plate,
     bevel(vertical, 10). Dosing chute pointing -Y at z=160. Portafilter fork holder below it.
   - grinder_hopper: separate, glass-like plastic_clear cone, top Ø 160 → bottom Ø 60, H 200,
     lid plastic_black. PIVOT: lift.
   - grinder_dial: grind adjustment collar Ø 110 steel_polished with knurl ribs.
     PIVOT: AXIS Z rotate 0–360°.
   - grinder_display: screen_glow 50×30 + 2 rubber buttons.
   - grinder_beans: bean fill insert in hopper (bean_medium, rough bumpy top via subsurf noise
     or small instanced beans on surface).

Machine must read as premium: chrome highlights, cream panels, walnut accents. AO pass on body + grinder.
```

### 3.5 Serveware — `cups`

```text
Use the `sculta` skill. Follow the Master Prompt. Batch name: cups.
All cups: revolve profile, rounded rim (bevel 1 mm), separate handle merged with overlap.
Each cup gets a liquid insert part (<cup>_coffee) and where relevant a foam/crema top part.

1. demitasse (espresso, 80 ml): Ø 62 top, Ø 40 foot, H 58, wall 4 (thick, heat-holding),
   ceramic_white, small ear handle. demitasse_saucer: Ø 120 × 15 with cup recess.
2. cappuccino_cup (180 ml): tulip shape Ø 90 top, H 65, ceramic_glaze_ink outside +
   ceramic_white inside (faces= selector). cappuccino_saucer Ø 150.
   cappuccino_foam: domed milk_foam cap with a latte-art heart: raised crema-colored inlay
   (crema mat on a heart-shaped extrude2d, 0.3 mm proud).
3. latte_glass (300 ml): straight glass tumbler Ø 80 × 110, glass. Layer inserts:
   latte_milk (bottom 60%), latte_coffee band, latte_foam top.
4. takeaway_cup (12 oz): paper_kraft tapered Ø 90 top / Ø 60 bottom × 110, rolled rim torus,
   paper_kraft sleeve band. takeaway_lid: separate plastic_black sip lid with raised dome + sip slot.
5. iced_glass (400 ml): tall glass Ø 85 × 150, glass, iced_glass_coffee insert,
   + 5 ice cubes as inst() of one ice part (rounded cubes 25 mm, bevel 3), randomized rotation.
6. mug: classic 350 ml Ø 85 × 95, stoneware_matte, D handle.
7. teaspoon: 130 long steel_polished.
```

### 3.6 Beans & consumables — `beans`

```text
Use the `sculta` skill. Follow the Master Prompt. Batch name: beans.

1. coffee_bean (hero micro-asset, must look real up close):
   - Ellipsoid 11 L × 8 W × 5.5 H: sphere scaled, flattened underside (cut with box, then bevel),
     domed top. Flat side has the centre crease: S-curved groove 0.8 deep (cut with a thin
     swept tube along a gentle S-curve), groove slightly darker.
   - subsurf(1) + smooth. Keep it low-poly enough for instancing (~300–600 tris).
   - Export 4 variants: bean_green, bean_light, bean_medium, bean_dark (same mesh, different mat).
2. bean_pile: 60–80 instanced beans (inst) forming a natural heap Ø 150 × 50, random rotations
   via comprehension with sin/cos-based pseudo-random offsets. bean_medium.
3. bean_bag: 1 kg coffee bag 160 W × 90 D × 260 H, paper_kraft, subsurf for pillow-soft sides,
   folded top roll (3 folds), one-way degassing valve (plastic_black disc Ø 18 + 3 tiny holes)
   on front, blank label panel (paper_filter color) for in-game texture. unwrap UVs.
4. bean_jar: glass storage jar Ø 110 × 180, glass, bean_jar_lid separate (oak lid + rubber seal),
   bean_jar_beans fill insert (bumpy top: surface of small instanced beans).
5. grounds_mound: pile of ground coffee Ø 70 × 25, grounds mat, soft irregular dome (subsurf).
6. espresso_puck: used puck Ø 58 × 15, grounds mat, slightly cracked top (2 shallow cut grooves).
7. filter_stack: 30 V60 paper filters stacked/nested (flattened cone shape 140×110), paper_filter.
8. milk_carton: 1 L carton 70×70×200, gable top, ceramic_white body with paint_sage band
   (faces=), plastic_black screw cap. unwrap UVs.
9. sugar_cube: 15 mm cube bevel 1, ceramic_white roughness 0.95; sugar_bowl Ø 90 ceramic_white.
10. condensed_milk_can: Ø 75 × 80 steel_brushed can, ring rims, paper label band (paper_filter).
```

---

## 4. Revision Prompt (use after reviewing a preview)

```text
Use the `sculta` skill. Continue batch <batch>. Do not rebuild unrelated parts.
`tx checkpoint` first. Fix:
- <part>: <problem> (e.g. "too thick — wall 4 → 2 mm", "spout too low", "color too orange").
- <part>: add <detail>.
Re-render quad view + blueprint, look at the PNG, confirm the fix, report part table delta
(only changed parts) and WT=ok NM=0 lines.
```

## 5. Engine hand-off notes (for later)

- Load each `public/<batch>.glb` with GLTFLoader; each named mesh = template, `.clone()` to spawn.
- Sculta bakes positions into vertices → re-centre each template on load (see `../game-test/src/main.js`).
- Set `scene.environment` (RoomEnvironment) or metal renders black.
- Fill levels: scale `*_liquid`/`*_coffee`/`*_foam` parts on Y (engine up) from their base.
