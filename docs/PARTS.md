# Built parts

Per-part triangle counts and motions, verified from `sculta eval --json --scene --unit mm`.
Spec: [SPEC.md](SPEC.md). Update these tables whenever parts change.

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

## Engine hand-off

- Load each `public/<batch>.glb` with `GLTFLoader`; each named mesh is a
  template — `.clone()` to spawn.
- Sculta bakes positions into vertices: **re-centre each template on load**.
- Set `scene.environment` (e.g. `RoomEnvironment`) — without it the metallic
  materials render black.
- Fill levels: scale `*_coffee` / `*_milk` / `*_foam` / `*_water` parts on Y
  from their base; they are modelled at full fill.
- Reference loader with re-centring: `../game-test/src/main.js`.
- Pivot comments are the authority for joints: build a `THREE.Object3D` pivot
  at the stated point/axis and parent the mesh to it.
