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

**Build order** (as originally planned): bar → tools → manual → espresso → cups → beans.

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
