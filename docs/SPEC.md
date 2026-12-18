# Asset specification (source of truth)

This is the original brief every batch was built from. Part names, dimensions,
materials and motions here are binding: a part name in the GLB must match exactly.

Where a built asset deliberately differs, the `.sculta` comment at that part
explains why. Most differences are walls bumped to 3 mm to clear `THIN_WALL`, and
the moka pot modelled exploded. Global rules (coordinates, geometry, part
splitting, palette, finish) live in [AUTHORING.md](AUTHORING.md#authoring-rules). The
material values live in `../assets/_palette.sculta`; built part tables are in [PARTS.md](PARTS.md).

**Scale reference:** counter height 900, counter depth 650. A mug is about 85 Ø × 95.
Use these to sanity-check proportions in the blueprint.

**Build order** (as originally planned): bar → tools → manual → espresso → cups → beans; then the
shop-management batches and the round-2 upgrade batches (counter … room).

## bar — Bar area

Source: `assets/bar.sculta` → `public/bar.glb`.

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

## tools — Shared tools

Source: `assets/tools.sculta` → `public/tools.glb`.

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

## manual — Manual brew

Source: `assets/manual.sculta` → `public/manual.glb`.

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

## espresso — Espresso

Source: `assets/espresso.sculta` → `public/espresso.glb`.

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

## cups — Serveware

Source: `assets/cups.sculta` → `public/cups.glb`.

All cups: revolve profile, rounded rim (bevel 1 mm), separate handle merged with overlap.
Each cup gets a liquid insert part (`<cup>_coffee`) and where relevant a foam/crema top part.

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

## beans — Beans & consumables

Source: `assets/beans.sculta` → `public/beans.glb`.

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

## furn — Café furniture

Source: `assets/furn.sculta` → `public/furn.glb`. Mechanics 8 (upgrades), 5 (cleanup), 2 (serving);
see [GAMEPLAY.md](GAMEPLAY.md).

1. cafe_table — Ø700 oak top 30 thick (top-rim bevel 3, unwrap UVs) at 750 H, steel_brushed Ø60 column,
   Ø450 × 20 round base. AO pass.
2. cafe_chair — 450 W × 460 D, seat 470 H, back 850 H. Oak seat + back slat, 4 steel_brushed legs +
   2 back uprights. AO pass.
3. cafe_bench — 1200 W × 400 D × 450 H, 5 oak slats on an oak under-rail, 4 steel_brushed legs.
4. cafe_sofa — 1600 × 800 × 800. cloth_linen base, back, arms and seat cushion merged into one part
   (separate cushions would need 2–3 mm air and read as floating), 4 oak feet. AO pass.
5. cafe_rug — 1400 (X) × 2000 (Y) × 15 cloth_linen slab, bevelled edge (15 not 8: THIN_WALL).
6. cafe_planter — Ø400 × 400 tile_terracotta pot, open-top revolve.
7. cafe_planter_foliage — grounds soil disc + bean_green stem and 5 radial leaves; separate from the
   pot (merging soil into the pot read as FLOATING_SHELL). Foliage has no palette macro.
8. display_case — 1200 × 500 × 1200 oak frame: 4 posts, top, bottom, back panel, 2 shelves. AO pass.
9. display_case_glass — 1060 × 8 × 1070 glass front pane, separate, 3 mm+ air from the frame.
   PIVOT: lift (remove for cleaning).
10. wall_art_1 / wall_art_2 — 600 × 800 portrait / 800 × 600 landscape, walnut frame 25 deep with a
    paper_filter canvas proud on −Y (blank, for in-game artwork). Wall-mounted.
11. table_number — 60 × 60 × 80 ceramic_white tent prism, blank faces.
12. napkin_holder — 130 × 130 × 120 steel_brushed open shell with a front slot, paper_filter napkin
    block merged inside.

All static except the display glass.

## promo — Promotion

Source: `assets/promo.sculta` → `public/promo.glb`. Mechanic 7 (paid influencer promotion).

1. smartphone — 75 W × 10 D × 150 H plastic_black body, bevelled. screen_glow screen proud on −Y
   with a bezel; camera bump on +Y.
2. camera — 140 × 80 × 100 plastic_black body, viewfinder hump on top-back, glass lens barrel on −Y
   with 2 raised chrome focus rings, rubber grip on +X, chrome shutter button.
3. ring_light — Ø450 lamp_glow ring standing vertical (facing −Y) on a steel_brushed tripod: Ø30
   pole 1800 tall, collar at 500 with 3 splayed legs, bracket bonding pole to ring, plastic_black
   phone clamp on an arm in the ring centre.
4. promo_poster — 600 × 8 × 900 paper_filter sheet, blank (8 not 3: THIN_WALL).
5. flyer_stack — 150 × 100 × 30 paper_filter block.
6. a_frame_sign — two walnut-framed panels (550 W) leaning together, feet 600 apart in Y, apex
   1000 H, walnut hinge bar on top; blank chalk faces on both outer sides (same inline override as
   `bar_menu_board`).
7. banner_stand — roll-up banner: aluminium_cast cassette 800 × 150 × 80, pole to a 700 top bar,
   paper_filter banner 700 × 10 × 1860, blank.

All static props (`PIVOT: none`, picked up / placed).

## clean — Cleanup

Source: `assets/clean.sculta` → `public/clean.glb`. Mechanic 5 (clean tables after customers leave).

1. trash_bin — Ø300 × 600 steel_brushed open-top hollow cylinder, 4 mm wall.
2. trash_bin_lid — Ø306 shallow dome flap (55 rise) with a hinge-bar knuckle on the back edge,
   steel_brushed, 2 mm clear above the bin rim. PIVOT: back rim AXIS: X rotate 0–100°.
3. bus_tub — 500 × 350 × 150 plastic_black open tub, 4 mm wall.
4. dish_rack — 500 × 500 × 80 steel_brushed crossing-bar grid on a base plate.
5. cleaning_rag — 300 × 300 × 10 cloth_linen folded slab, bevel + subsurf.
6. spray_bottle — Ø80 × 260 plastic_clear body + neck, plastic_black trigger head with nozzle
   pointing −Y and trigger lever, one solid shell.
7. broom — rubber bristle block + 300 × 60 × 80 plastic_black head on the floor, oak handle to 1500.
8. dustpan — 300 × 260 plastic_black pan, 30 mm back/side walls (open −Y), short handle.
9. mop — Ø350 cloth_linen head on the floor, oak handle to 1400.
10. mop_bucket — 450 × 450 × 430 plastic_black wringer bucket on 4 rubber casters.
11. wet_floor_sign — 300 W paint_cream A-frame, apex 900, feet ~350 apart in Y, blank faces.

Broom, dustpan, mop, rag and spray bottle are picked up by the handle/body; the rest are static.

## people — Characters

Source: `assets/people.sculta` → `public/people.glb`. Mechanics 1, 2, 4, 7. Layout follows
`../game-test/human.sculta`, re-authored in mm.

Three ~1750 mm figures, origin between the feet, facing −Y, lanes X = 0 / 800 / 1600. Each is 10
separate parts so the engine can rig them: `<who>_head` (skull + ears + neck), `_hair`, `_torso`,
`_pelvis`, `_arm_upper_l/r`, `_arm_lower_l/r` (forearm + hand), `_leg_l/r` (hip to floor, shoe
merged). `_l` is the +X side. Segments keep 4–5 mm air (elbows flush).

| character | torso | pelvis / legs | hair | extra |
| --- | --- | --- | --- | --- |
| `barista` | paint_sage | ceramic_glaze_ink | bean_dark | cloth_linen apron + brass nametag merged on the front of the torso |
| `customer` | cloth_linen | ceramic_glaze_ink | bean_medium | one body; a/b/c variants are engine-side tints |
| `influencer` | paint_cream | plastic_black | walnut | slimmer build, longer hair |

Skin (head, forearms) is the one inline override: `mat("skin", color=(0.87,0.67,0.55), roughness=0.6)`
— the palette has no skin value.

| joint (relative to lane X) | point (mm) | axis | motion |
| --- | --- | --- | --- |
| neck | (0, 0, 1402) | X | rotate ±25 (Y ±15) |
| waist (rig root, pelvis) | (0, 0, 897) | X | torso bends ±20 |
| shoulder | (±222, 0, 1420) | X | rotate −60..180 |
| elbow | (±222, 0, 1141) | X | rotate 0–150 |
| hip | (±95, 0, 695) | X | rotate ±45 |

No knee/ankle/wrist joints; rigging and animation are engine work.

## stock — Stock and deliveries

Source: `assets/stock.sculta` → `public/stock.glb`. Mechanic 3 (buy coffee and milk from a distributor).

1. coffee_sack — 30–60 kg distributor sack, 600 × 400 × 860 paper_kraft pillow body (bevel + subsurf),
   gathered neck with tied cord and knot, blank paper_filter label panel on −Y. unwrap UVs.
2. milk_crate — 330 × 330 × 280 plastic_black open-top crate, 4 mm walls, thick top rim, 3 vent slots
   per side, oval hand-holds on two sides.
3. delivery_box — 400 × 300 × 250 paper_kraft box, flap-seam groove crossed by a paper_filter tape strip.
4. storage_rack — 1200 × 450 × 1800 steel_brushed: 4 uprights, 4 shelves, X-bracing on the back,
   plastic_black levelling feet. AO pass.
5. stock_bin — 400 × 300 × 200 plastic_clear open bin, rounded corners, 3 mm wall, front label holder.
6. stock_bin_lid — 406 × 306 × 15 plastic_black lid with grip bar, 3 mm above the rim. PIVOT: lift 0–80.
7. syrup_bottle — Ø70 × 280 glass bottle (one revolve with neck), plastic_black pump head + side nozzle.
8. cup_sleeve_stack — Ø90 × 92, 5 nested paper_kraft sleeve rings.
9. napkin_stack — 200 × 100 × 80 paper_filter block, sheet-edge grooves on all sides.

## shop — Shop shell and exterior

Source: `assets/shop.sculta` → `public/shop.glb`. Mechanic 8 (upgrade / decorate the shop).

1. wall_panel — 1000 × 100 × 2400 paint_cream wall, 150 mm oak skirting, oak chair rail at z=900.
   Tileable; unwrap UVs.
2. cafe_door_frame — 1000 × 100 × 2200 oak frame, 800 × 2000 opening.
3. cafe_door — 780 × 50 × 1990 oak leaf centred in the frame opening (10 mm air sides, 5 mm top/bottom),
   glazed window, chrome push bar, steel kick plate. PIVOT: +X edge AXIS: Z rotate 0–100.
4. window_frame — 1200 × 80 × 1500 walnut frame, applied centre mullion, proud sill.
5. window_glass — 1090 × 12 × 1440 glass pane inside the frame opening, 5 mm air all round.
6. ceiling_light — Ø500 copper hemisphere shade (8 mm wall: THIN_WALL), chrome canopy plate + cable.
   Origin at the ceiling, hangs at z<0 (like `bar_pendant_lamp`).
7. ceiling_light_bulb — Ø90 lamp_glow sphere inside the shade mouth. Lifted out to replace.
8. exterior_sign — 1200 × 150 × 600 walnut box, blank paint_cream face proud on −Y, two steel_brushed
   wall brackets.
9. awning — 2000 × 800 sloped cloth_linen canopy (back 500 H, front 300 H), 5 paint_sage stripes,
   2 steel_brushed support arms, scalloped valance. One shell.

## staff — Staff and money

Source: `assets/staff.sculta` → `public/staff.glb`. Mechanics 4 (baristas: salary, bonuses) and 6
(revenue, operational costs, rent).

1. apron — ~600 × 10 × 809 cloth_linen apron (bib over a wider skirt, chest pocket, neck strap)
   hanging from a steel_brushed wall hook.
2. nametag — 60 × 3 × 25 brass plate.
3. time_clock — 200 × 120 × 300 paint_cream wall unit, screen_glow display, card slot, plastic_black
   card rack on top.
4. schedule_board — 900 × 25 × 600 walnut frame, paper_filter sheet held by 4 brass pins (blank).
5. wage_envelope — 220 × 110 × 9 paper_kraft envelope with flap, peeking paper edge, brass seal.
6. calculator — 150 × 200 × 64 plastic_black base with a tilted keypad: screen_glow display, 4 × 5
   rubber keys.
7. cash_register — 380 × 420 × 250 plastic_black till: drawer seam, angled 3 × 3 rubber keypad,
   screen_glow customer display on a steel_brushed post.
8. bill_stack — 160 × 80 × 20 paint_sage notes with a paper_filter band.
9. coin_stack — Ø25 × 15, 5 brass coins.
10. ledger — 300 × 220 × 30 walnut cover, paper_filter page block with page-edge grooves.
11. locker — 400 × 450 × 1800 paint_sage body.
12. locker_door — ~396 × 20 × 1790 paint_sage, 2 mm in front of the body in the same lane: vent slots,
    chrome handle, nameplate holder. PIVOT: +X edge AXIS: Z rotate 0–110.
13. safe — 450 × 450 × 608 steel_brushed, bevelled edges, 4 rubber feet.
14. safe_door — ~430 × 49 × 580 steel_brushed, raised rim, chrome dial with ticks, chrome handle.
    PIVOT: +X edge AXIS: Z rotate 0–110.
15. laptop — 350 × 250 × 23 aluminium_cast base, 4 × 10 plastic_black keys, trackpad inset.
16. laptop_lid — 350 × 240 × 8 aluminium_cast, screen_glow inner face, modelled open ~100°.
    PIVOT: rear hinge AXIS: X rotate 0–110.
17. rent_notice, utility_bill — 210 × 2 × 297 (A4) paper_filter sheets, blank.

The till drawer is `pos_drawer` (batch `pos`), reused rather than duplicated.

## pos — Ordering and serving

Source: `assets/pos.sculta` → `public/pos.glb`. Mechanics 1 (ordering), 2 (serving), 6 (income).

1. pos_terminal — steel_brushed swivel stand (weighted base, post, cap) + 220 × 16 × 260 tablet tilted
   20°, plastic_black bezel, screen_glow face.
2. pos_drawer — 400 × 400 × 100 steel_brushed cash drawer: front seam, chrome lock, recessed tray, pull
   handle. PIVOT: front face AXIS: Y slide −Y 0–300. Also the till drawer for `cash_register` (staff).
3. card_reader — 80 × 150 × 50 plastic_black handheld: screen_glow display, 3 × 4 rubber keypad, card slot.
4. receipt_printer — 150 × 200 × 130 plastic_black, rounded lid, paper exit slot.
5. receipt_paper — ~55 × 2 × 140 paper_filter strip rising 2 mm above the slot. PIVOT: slide +Z 0–100.
6. order_ticket — 80 × 2 × 120 paper_filter card with engraved print lines.
7. ticket_rail — 600 × 40 × 60 steel_brushed channel holding 3 paper_filter tickets.
8. menu_stand — 200 × 150 × 330 walnut easel with a blank face panel.
9. queue_post — Ø300 × 1050 chrome stanchion, weighted base, belt-cassette head.
10. queue_rope — ~1480 sagging cloth_linen rope, chrome ball end clips.
11. service_bell — Ø70 × 80 walnut base, chrome dome, rubber plunger.
12. serving_tray — 450 × 350 × 35 walnut tray, raised rim, handle cut-outs.
13. tray_stand — 450 × 380 × 700 two crossed oak X-frames, 2 cloth_linen straps (fixed open, no fold).
14. cup_carrier — ~270 × 270 × 45 paper_kraft 4-cup carrier, centre handle tab.
15. condiment_caddy — 200 × 120 × 120 walnut, 3 compartments, paper_filter napkins in one.
16. straw_caddy — Ø100 × 200 steel_brushed cylinder, 6 plastic_clear straws.

Small props are picked up; the rest are static.

## counter — L bar with customer seating

Source: `assets/counter.sculta` → `public/counter.glb`. Mechanics 1 (ordering), 2 (serving: customers
seated at the bar, facing the barista), 8 (upgrades); see [GAMEPLAY.md](GAMEPLAY.md). `bar_counter`
stays as the straight variant.

1. bar_counter_l — L-shaped hero counter: long leg 3600 (X) × 650 D, short leg returning +Y 1800 ×
   650 D at the +X end; outer (+X/−Y) corner rounded (body R500, ledge outer R750, ledge/upstand
   inner R350, one arc centre). Barista works inside the L, customers sit outside. Body 860 H
   paint_sage, fluted half-round ribs (pitch 30, Ø24) on the straight customer faces, plastic_black
   toe-kick recess 80 H; the curve stays plain. Walnut work top 40 thick at 860–900 over the whole L
   (unwrap). Customer raised ledge: walnut 40 thick at 1060–1100, 400 deep, 250 overhang for knee
   space, on a paint_sage upstand 150 thick. Hidden seams overlap 2 mm; visible surfaces land on
   the stated heights. Brass foot rail Ø50 at z=230, 180 out from the customer face, following both
   legs and the curve on 5 brass brackets. 3 open barista-side cubbies (500 × 300 × 400) cut into
   the inside faces. AO pass.
   Seat anchors (4 seats, long-leg customer side, 600 pitch, 375 out from the body face):
   (450, −700, 0), (1050, −700, 0), (1650, −700, 0), (2250, −700, 0), in authored coordinates
   (part bbox x 0…3850, y −575…2100): subtract the bbox centre (1925, 762.5) after the engine
   re-centres the template.
2. bar_stool_high — backless stool, seat top 760 (340 below the ledge). Ø380 leather_brown bevelled
   cushion, 4 steel_brushed legs splayed 8°, torus foot ring at z=300. AO pass.
3. bar_stool_back — seat top 760, rattan seat, paint_charcoal steel frame: 4 splayed legs, 2 continuing
   as back uprights joined by a curved tube backrest (top 1000), foot ring at z=300. AO pass.

All static (`PIVOT: none`).

## till — Cashier tablet and cash drawer

Source: `assets/till.sculta` → `public/till.glb`. Mechanics 1 (ordering), 6 (revenue); see
[GAMEPLAY.md](GAMEPLAY.md). The stand sits on top of the drawer; `pos_drawer`/`pos_terminal` stay as
the older till variant.

1. cash_drawer — 410 W × 415 D × 100 H plastic_black housing, 5 mm walls, open cavity on the −Y
   front (5 mm lip frame), flat top for the tablet stand. Chrome key-lock cylinder straddles the
   front-top lip. PIVOT: none (static; counter-mounted).
2. cash_drawer_tray — same lane, nested in the housing cavity (2–2.5 mm air on sides/bottom, 7.5 mm
   top, ~30 mm back; front panel flush with the housing front). 390 × 380 × 80 plastic_black
   open-top tray: back row of 5 note slots (4 dividers), each crossed by a steel_brushed spring-clip
   bar; front row of 8 round coin cups (Ø40, 20 deep) cut into a raised pad; recessed finger pull.
   PIVOT: front panel centre AXIS: Y MOTION: slide −Y 0–300.
3. tablet_stand — aluminium_cast: weighted base Ø200 × 15, neck Ø25 × 150, swivel cap Ø120 × 30
   (one revolve). Cradle (backing plate + bottom lip + 2 side lips) tilted back 15°, sunk into the
   cap. PIVOT: base centre AXIS: Z MOTION: rotate 0–180 (swivel to face the customer).
4. tablet — 250 W × 8 D × 175 H landscape plastic_black slab, small bevel, screen_glow face
   234 × 159 straddling the −Y face. Same lane and same −15° tilt as the stand; 2 mm air to the
   cradle lips, ~8 mm to the cap. PIVOT: cradle centre AXIS: Z MOTION: follows tablet_stand swivel;
   lift out.
5. qris_stand — 148 W × 210 H face (standing 203.6 H) × 80 D bent 3 mm acrylic_white A5 stand,
   15° rearward lean, rounded front-bottom bend and flat rear foot. Raised geometric QR is decorative,
   not scannable; blank logo zone and abstract print bars. PIVOT: none (static; counter prop).
6. edc_terminal — 78 W × 168 L × 57 H body (80 W over grip ribs, 61.75 H with screen/keycaps),
   silicone_grey body and plastic_black deck, screen_glow screen, 3 × 4 bakelite keypad with generic
   0–9/*/# legends, grey/red/yellow/green function keys, nav keys, front chip slot and rear mag-stripe groove.
   PIVOT: base centre AXIS: Z MOTION: lift 0–300.
7. edc_card — 54 W × 86 L × 2 H paint_charcoal card (2.4 H with raised details), brass chip and
   steel_brushed number bars; inserted 30 mm into the EDC slot.
   PIVOT: card centre AXIS: Y MOTION: slide −Y 0–60.

## seat — Sofa and chair variants

Source: `assets/seat.sculta` → `public/seat.glb`. Mechanic 8 (upgrades); see [GAMEPLAY.md](GAMEPLAY.md).
Cushions are merged into each body (separate cushions would need 2–3 mm air). AO pass on every part.

1. sofa_armless_2 — 1400 × 800 × 780 armless 2-seater: leather_brown base + backrest + 2 seat
   cushions (two bevelled boxes, 20 mm seam, each overlapping into the base), 4 slim paint_charcoal
   28 mm square steel legs.
2. sofa_armless_3 — 2000 × 850 × 760 armless 3-seater, velvet_green, 3 seat + 3 back cushions, oak
   tapered legs (cone r14 at the floor → r24 under the frame).
3. sofa_module — 800 × 850 × 760 single armless module that tiles side by side (flat flush ±X sides
   at exactly ±400, top-rim bevel only), cloth_linen, recessed walnut plinth.
4. sofa_banquette — 1800 × 600 × 1100 wall booth bench: walnut plinth, velvet_green seat at 460,
   tall back against +Y with 12 half-round vertical tufting ribs straddling its front face.
5. chair_bistro — paint_charcoal tube frame (r9), round oak seat Ø380 at 460, arc-tube hoop back to
   820, 4 splayed legs with a ring stretcher at z=130.
6. chair_rattan — oak frame (4 legs, rear pair continuing as back posts, 4 apron rails), rattan seat
   panel (top 460) and flat back panel (top 790) with a crossed-slat lattice on its face.
7. chair_shell — solid one-piece moulded seat + back (4-level loft, `smooth(35)`), paint_cream, seat
   ~460, back top 790, 4 splayed Ø30 oak dowel legs overlapping the underside 5 mm.
8. chair_lounge — low armchair 750 × 780 × 760, leather_brown, rounded arms (bevel + subsurf),
   seat 400, proud back cushion, 4 short walnut feet.

All static.

## table — Table variants

Source: `assets/table.sculta` → `public/table.glb`. Mechanic 8 (upgrades); see [GAMEPLAY.md](GAMEPLAY.md).

1. table_oval — 1400 × 800 oval marble top 30 thick at 720–750 (round top squashed 0.5714× in
   Y after the top-rim bevel), 2 steel_brushed pedestal columns at x=±400 on round base plates,
   overshooting 2 mm into the base and 4 mm into the top.
2. table_rect_4 — 1200 × 700 × 750 rectangle, oak top 30 (top-rim bevel), 4 paint_charcoal
   40 × 40 square steel legs + a paint_charcoal apron frame under the top, overlapping ≥1 mm.
3. table_square_2 — 700 × 700 × 750 two-seater, concrete top 30 (bevelled), single
   steel_brushed column on a cross base (2 crossed 80 × 80 flat bars, Ø100 feet at the ends).
4. table_high — bar-height Ø600 × 1050, walnut round top 30, steel_brushed Ø60 column, Ø450 base
   disc, torus foot ring at z=300 joined to the column by 3 tube spokes.
5. table_coffee — 1000 × 500 × 420 low coffee table, rounded-rectangle walnut top (R80 corners via
   `bevel(vertical)`), 4 oak tapered legs (cone, wide end up), inset from the corners.
6. table_bistro_marble — Ø600 × 750, marble round top 25, paint_charcoal cast-iron tripod: central
   column + 3 splayed tube legs ending above the floor on Ø44 flush foot pads.

All static.

## plants — Desk and container plants

Source: `assets/plants.sculta` → `public/plants.glb`. Mechanic 8 (upgrades); see [GAMEPLAY.md](GAMEPLAY.md).
Each plant is a pot part + a `_foliage` part (soil + stems + leaves, one shell) in the same lane, the
`cafe_planter` pattern. Leaves are leaf_green / leaf_dark, soil grounds. All static (lift the whole
plant).

1. plant_succulent / plant_succulent_foliage — Ø110 × 90 ceramic_white desk pot; 9-leaf rosette of scaled spheres in
   two rings.
2. plant_cactus / plant_cactus_foliage — Ø100 × 90 tile_terracotta desk pot; ribbed column Ø60 × 180 (8 ribs),
   domed top, 1 elbow-tube arm.
3. plant_snake / plant_snake_foliage — Ø160 × 170 ceramic_glaze_ink pot; 7 tapered sword leaves 400–550 tall,
   slight outward lean.
4. plant_pothos / plant_pothos_foliage — Ø140 × 120 stoneware_matte shelf pot; leafy mound + 5 trailing vines that
   clear the rim and drape outside the pot to z=−220 (exception: origin stays at the pot bottom), each
   with 2 leaf discs.
5. plant_herb / plant_herb_foliage — 400 × 120 × 100 oak windowsill trough; soil block + 3 herb clumps.
6. plant_fiddle / plant_fiddle_foliage — Ø450 × 450 concrete floor pot; curved trunk to 1600 + 14 oval leaves
   (250 × 150 × 6) on short petioles spiralling at the golden angle.
7. plant_monstera / plant_monstera_foliage — Ø500 × 400 rattan basket pot (16 vertical ribs); 7 fanned stems (spread
   ~Ø1000, top ~960), each ending in a split leaf (disc with 4 edge slots, solid hub).
8. plant_olive / plant_olive_foliage — 450 × 450 × 450 concrete square planter (18 mm walls); slim trunk to ~1040,
   ~10 overlapping leaf_dark canopy spheres up to ~1220.
9. planter_trough / planter_trough_foliage — 1200 × 300 × 450 walnut room-divider trough (18 mm walls); subsurf'd
   leaf_green hedge rising 150 above the rim.

## decor — Chalkboards, books, tissue and small decor

Source: `assets/decor.sculta` → `public/decor.glb`. Mechanics 8 (upgrades), 2 (serving: tissue on
tables); see [GAMEPLAY.md](GAMEPLAY.md). Wall parts have their back at +Y.

1. menu_chalkboard — wall. 1200 × 30 × 900 walnut frame, recessed chalk face (inline override,
   same as `bar_menu_board`), walnut chalk ledge along the bottom front. Face ships blank.
2. menu_chalkboard_tall — wall. 600 × 30 × 1500, same build.
3. book_rack — 900 × 300 × 1800 oak carcass (2 sides, top, bottom, back panel, 4 shelves → 5 bays).
   Detailed hardcover books merged per bay: cloth covers (6-colour cycle: cloth_burgundy,
   cloth_navy, velvet_green, cloth_mustard, leather_brown, paint_cream) with recessed paper_page
   blocks, 2 brass spine bands and narrow spine labels; 24 mm pitch, sinks 1 mm into the shelf.
   5 bays (16/8/8/14/16 books), 2 bays partly empty (right side free) with paint_charcoal
   L-bookends, 1 bay with a 3-book lying stack. AO pass, flat shading. Budget trimmed to
   keep the scene under 190k tris.
4. book_stack — table decor: 3 stacked books, ~250 × 180 footprint, 110 total height,
   yaw-rotated (8°/−12°/15°), each sunk 1 mm into the one below. Cloth top/bottom boards
   + spine in cloth_burgundy / cloth_navy / cloth_mustard with paper_page blocks visible
   between the boards. Picked up whole.
5. tissue_popup_holder — 140 × 100 × 80 steel_brushed pop-up dispenser shell (4 mm walls), oval
   slot through the top.
6. tissue_popup — paper_filter oval tuft rising 35 through the slot, 3–5 mm air from the slot and
   holder. PIVOT: slot centre AXIS: Z MOTION: pull +Z 0–150.
7. tissue_box — 240 × 125 × 95 walnut facial-tissue cover, 6 mm walls, oval top opening, open
   bottom.
8. tissue_box_tuft — paper_filter tuft through the opening, 35 above the roof. PIVOT: opening
   centre AXIS: Z MOTION: pull +Z 0–150.
9. vase — Ø120 × 250 ceramic_glaze_ink bud vase, one closed revolve profile, open top. Picked up.
10. wall_clock — wall. Ø350 × 40 walnut rim, recessed paint_cream face, 12 plastic_black hour
    markers straddling the face, centre boss.
11. wall_clock_hand_h — plastic_black hour hand (~90), 3 mm air in front of the boss.
    PIVOT: face centre AXIS: Y MOTION: rotate 0–360.
12. wall_clock_hand_m — minute hand (~140), 3 mm air in front of the hour hand.
    PIVOT: face centre AXIS: Y MOTION: rotate 0–360.

All static except the tissue tufts (pull) and the clock hands (rotate).

## games — Board-game corner

Source: `assets/games.sculta` → `public/games.glb`. Static table and shelf decor; no board-game mechanics.
All parts are picked up whole. Printed graphics are pure geometry; the paper and cloth palettes use Unity
triplanar surfaces.

1. `onu_box` — 90 × 25 × 135 red card-game box (bevel all) with a 90 × 4 × 18 hanger tab
   (euro-slot cut) above it; front geometry: four 26 × 40 card panels (tilted, `card_white`
   frames + colour fields + white ovals), a three-card window, four colour bars and a yellow ONU
   wordmark; +X side carries four colour stripes. Bbox ~98 × 26 × 153.
2. `onu_cards` — 56 × 87 × 12 `card_white` deck with three stacked 48 × 78 card faces
   (`plastic_red`, `plastic_yellow`, `plastic_green`, 0.5 mm sinks) and a white oval on top.
3. `stack_tower_box` — 105 × 105 × 290 red game box (bevel all): yellow ONU wordmark, twelve
   stepped colour bars, three `card_white` photo discs (Ø28) on the front face.
4. `stack_tower` — 16 alternating levels of three 75 × 25 × 15 walnut/oak blocks (24 mm pitch,
   1 mm block and layer overlap; 225 H) — a clean, upright Jenga/UNO-Stacko tower.
5. `card_box_red` / `card_box_black` — 64 × 20 × 90 `card_white` tuck boxes (bevel all) with a
   front thumb-notch, flap groove, `brass` band, 11-dash arched title, six small title dashes and
   a three-layer spade emblem; ink `plastic_red` / `plastic_black`.
6. `playing_cards_fan` — four 63 × 88 × 2 `card_white` cards fanned at −15/−5/+5/+15° about a
   shared corner (0.5 mm sinks); each carries a colour field (red/yellow/blue/black) and white oval.
7. `chess_board` — 400 × 400 × 30 `walnut` board (bevel top rim, unwrap): 32 45 × 45 `oak`
   inlays in an 8 × 8 checker, `brass` 2 mm frame strips and 16 `paint_cream` rank/file dots on
   the bottom and left border; no pieces.

All parts static; board-game corner is visual decor only.

## rack — Wall racks

Source: `assets/rack.sculta` → `public/rack.glb`. Mechanic 8 (upgrades); see [GAMEPLAY.md](GAMEPLAY.md).
All six parts are wall-mounted: back face on the wall plane (+Y), static.

1. wall_shelf_floating — 900 × 220 × 40 oak floating shelf; hidden support implied (no bracket
   geometry), 2 mm bevel on all edges.
2. wall_rack_pipe — industrial shelf, ~800 H: 2 oak boards 1000 × 250 × 30 at z=350/770 on a
   paint_charcoal pipe frame (2 Ø27 uprights at x=±400 against the wall, a horizontal arm under each
   board, round wall flanges at each upright's ends).
3. wall_rack_peg — Shaker peg rail: oak board 1000 × 20 × 90, 6 turned oak pegs (revolve, Ø25 bead
   near the tip, 80 mm proud of the board face) at 160 mm spacing.
4. wall_rack_mug — 600 × 20 × 300 walnut board, 2 rows × 5 chrome J-hooks (polyline tube r4.5,
   3 mm embedded in the board).
5. wall_rack_grid — 600 × 20 × 900 paint_charcoal wire grid: 15 mm frame, 7 vertical + 11
   horizontal r4.5 rods on a 75 mm pitch, 4 merged S-hooks hanging off the top rod.
6. wall_rack_cup — 2-tier steel_brushed cup shelf 800 × 200 × 400 (over the espresso machine):
   back strip + 2 side panels carrying 2 shelf plates, each tier with a low 3-sided r5 gallery rail.

Hooks project past the nominal 20 mm depth of the mug and grid racks.

## lights — Lamp variants

Source: `assets/lights.sculta` → `public/lights.glb`. Mechanic 8 (upgrades); see [GAMEPLAY.md](GAMEPLAY.md).
Ceiling parts have their origin at the ceiling (z=0) and hang at z<0, like `ceiling_light`. Every
bulb is a separate lamp_glow part in its fixture's lane: PIVOT: socket AXIS: Z MOTION: unscrew
0–360 (lifted to replace).

1. spot_track — ceiling. Track rail 1500 × 40 × 35 paint_charcoal hanging 2 mm below z=0, 2 Ø80 × 10
   feed canopies at the ends.
2. spot_head — track spotlight template in spot_track's lane: adaptor 3 mm below the rail, U yoke,
   Ø70 × 120 paint_charcoal can aimed down-forward, lamp_glow lens merged at the open end.
   PIVOT: adaptor top AXIS: Z MOTION: yaw 0–360; yoke AXIS: X MOTION: tilt 0–90. The engine clones
   it along the track.
3. spot_recessed — ceiling downlight: Ø120 steel_brushed trim ring flush at z=0 (8 tall), open
   tapered baffle to z=−70; nothing above the ceiling plane.
4. spot_recessed_lens — lamp_glow lens disc inside the baffle, ≥21 mm clear. PIVOT: none (lifted to
   replace).
5. pendant_globe — ceiling: brass canopy Ø100, cable 700, brass socket, Ø300 hollow glass globe
   (6 mm wall) with an open Ø100–130 neck bridged by a brass ring + spoke (vented, not sealed).
6. pendant_globe_bulb — Edison bulb Ø100 inside the globe, ~94 mm clear.
7. pendant_cage — ceiling Edison cage: canopy + cable 600 + socket, 8 paint_charcoal wire ribs
   between a Ø40 top ring and a Ø160 bottom ring, ~Ø190 × 250.
8. pendant_cage_bulb — exposed Edison bulb Ø90, ~46 mm clear of the ribs.
9. wall_sconce — wall (back at +Y): brass back plate, brass arm ~197 out (−Y), cloth_linen drum shade
   Ø200 × 180 (open top/bottom, 6 mm wall) on a small spider.
10. wall_sconce_bulb — bulb Ø60 centred in the shade.
11. floor_lamp — arc lamp: marble base 300 × 300 × 40, steel_brushed bezier arc to ~1900 H reaching
    ~1200 in +X, copper dome shade Ø350 (open bottom) at the arc end.
12. floor_lamp_bulb — bulb Ø70 inside the dome.
13. table_lamp — ceramic_glaze_ink revolve base Ø140 × 250, brass stem/harp, cloth_linen drum shade
    Ø300 × 220 (open top/bottom, 6 mm wall). Picked up.
14. table_lamp_bulb — bulb Ø60 inside the harp, ~9 mm clear of each wire.

All static except the bulbs (unscrew) and spot_head (yaw/tilt).

## room — Environment kit

Source: `assets/room.sculta` → `public/room.glb`. Mechanic 8 (upgrades); see [GAMEPLAY.md](GAMEPLAY.md).
Modular tileable pieces the engine snaps into a room shell. Floors and walls are exactly 1000 on
their tiling axis; walls match `wall_panel` (100 thick, 2400 H). All static.

1. floor_wood — 1000 × 1000 × 15 oak plank floor, 8 planks (125 wide) separated by 2 mm-deep
   grooves, plus a staggered butt-joint groove per plank.
2. floor_concrete — 1000 × 1000 × 15 polished concrete, one shallow saw-cut seam across the middle.
3. floor_checker — 1000 × 1000 × 10 ceramic_white slab with 8 paint_charcoal inlays (248 × 248,
   1 mm sunk / 0.75 mm proud) in a 4 × 4 checker.
4. wall_brick — 1000 × 100 × 2400: concrete core (mortar colour) + brick bricks (215 × 65, 10 mm
   joints, running bond, 8 mm proud / 1 mm sunk), clipped to the module edges (half-bricks at the
   ends). AO, unwrap.
5. wall_wainscot — 1000 × 100 × 2400: paint_sage upper + oak wainscot lower 1100 (4 raised panels),
   oak chair rail at z=1100, oak skirting strip. AO, unwrap.
6. wall_tile — 1000 × 100 × 2400: ceramic_white tiles (150 × 150, running bond, 5 mm joints;
   course height doubled from 75 to recover scene triangle budget) over the full face on a
   paint_cream core — the bar back wall. AO, unwrap.
7. wall_corner — 100 × 100 × 2400 paint_cream corner post closing an inside or outside corner. AO.
8. column_round — Ø400 × 2400 concrete column with Ø460 base and capital rings. unwrap.
9. baseboard — 1000 × 20 × 100 walnut skirting, bevelled top edge. unwrap.
10. ceiling_panel — 1000 × 1000 × 60 acoustic panel. Origin exception: the ceiling plane (z=0),
    hangs at z<0 like `ceiling_light`. paint_charcoal backer 20 thick + 16 oak slats (40 wide,
    22.5 gaps) sunk 1 mm into it. unwrap.
11. partition_half — 1200 × 150 × 1100 paint_cream half wall, walnut cap overhanging the body
    (bbox 1250 × 180 × 1140) with a slot groove on top for the glass. unwrap.
12. partition_half_glass — 1160 × 10 × 700 glass pane standing in the cap slot, ≥5 mm air on every
    side. Same lane as partition_half.
13. wall_wainscot_window — 2000 × 100 × 2400 wainscot wall (as wall_wainscot) with a 1206 × 1506
    opening, sill 797, for shop window_frame.

## Revision request template

After reviewing a preview PNG, ask for fixes in this shape (paste into Claude Code):

```text
Continue batch <batch>. Do not rebuild unrelated parts.
Fix:
- <part>: <problem> (e.g. "too thick — wall 4 → 2 mm", "spout too low", "color too orange").
- <part>: add <detail>.
Re-render quad view + blueprint, look at the PNG, confirm the fix, report the part
table delta (only changed parts) and confirm build + lint stay clean.
```
