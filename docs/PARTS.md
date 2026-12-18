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
| pf_basket | 1,944 | lift |
| pf_puck | 188 | knock out |
| tamper | 1,848 | picked up, presses Z |
| distributor | 238 | rotate Z 0–360° (level bed) |
| milk_pitcher | 1,086 | tilt to pour (X 0–40°) |
| milk_pitcher_milk | 384 | fill level |
| milk_pitcher_foam | 256 | fill level |
| shot_glass | 956 | static |
| shot_glass_coffee | 128 | fill level |
| shot_glass_crema | 128 | fill level |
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

### furn

| part | tris | motion |
| --- | --- | --- |
| cafe_table | 776 | static |
| cafe_chair | 276 | static |
| cafe_bench | 256 | static |
| cafe_sofa | 320 | static |
| cafe_rug | 44 | static |
| cafe_planter | 512 | static |
| cafe_planter_foliage | 1,382 | static |
| display_case | 366 | static |
| display_case_glass | 12 | lift |
| wall_art_1 | 40 | static (wall) |
| wall_art_2 | 40 | static (wall) |
| table_number | 32 | picked up |
| napkin_holder | 64 | static |

### promo

| part | tris | motion |
| --- | --- | --- |
| smartphone | 124 | picked up |
| camera | 922 | picked up |
| ring_light | 4,038 | static |
| promo_poster | 12 | static (wall) |
| flyer_stack | 12 | picked up |
| a_frame_sign | 102 | static |
| banner_stand | 186 | static |

### clean

| part | tris | motion |
| --- | --- | --- |
| trash_bin | 480 | static |
| trash_bin_lid | 538 | hinge, rotate X 0–100° |
| bus_tub | 44 | picked up |
| dish_rack | 1,920 | static |
| cleaning_rag | 192 | picked up |
| spray_bottle | 404 | picked up |
| broom | 116 | picked up |
| dustpan | 170 | picked up |
| mop | 1,086 | picked up |
| mop_bucket | 772 | static (rolls) |
| wet_floor_sign | 32 | static |

### people

Per character (`barista_`, `customer_`, `influencer_` prefix; l/r identical):

| part | tris | motion |
| --- | --- | --- |
| head | 1,040 | neck, rotate X ±25 |
| hair | 502 | follows head |
| torso | 420 barista / 284 others | waist bend ±20 |
| pelvis | 188 | rig root |
| arm_upper_l / _r | 280 each | shoulder, rotate X −60..180 |
| arm_lower_l / _r | 192 each | elbow, rotate X 0–150 |
| leg_l / _r | 384 each | hip, rotate X ±45 |

Totals: barista 3,862 · customer 3,726 · influencer 3,726 (11,314 for the batch).

### stock

| part | tris | motion |
| --- | --- | --- |
| coffee_sack | 1,214 | static |
| milk_crate | 456 | picked up |
| delivery_box | 72 | picked up |
| storage_rack | 592 | static |
| stock_bin | 232 | static |
| stock_bin_lid | 108 | lift 0–80 |
| syrup_bottle | 1,834 | picked up |
| cup_sleeve_stack | 1,600 | static |
| napkin_stack | 356 | static |

### shop

| part | tris | motion |
| --- | --- | --- |
| wall_panel | 56 | static (tileable) |
| cafe_door_frame | 32 | static |
| cafe_door | 268 | hinge, rotate Z 0–100° |
| window_frame | 130 | static |
| window_glass | 12 | static |
| ceiling_light | 994 | hangs from z=0 at ceiling |
| ceiling_light_bulb | 352 | lifted to replace |
| exterior_sign | 96 | static (wall) |
| awning | 7,534 | static |

### staff

| part | tris | motion |
| --- | --- | --- |
| apron | 296 | static (hook) |
| nametag | 12 | picked up |
| time_clock | 210 | static (wall) |
| schedule_board | 1,230 | static (wall) |
| wage_envelope | 144 | picked up |
| calculator | 626 | picked up |
| cash_register | 348 | static |
| bill_stack | 100 | picked up |
| coin_stack | 92 | picked up |
| ledger | 80 | picked up |
| locker | 12 | static |
| locker_door | 272 | hinge, rotate Z 0–110° |
| safe | 488 | static |
| safe_door | 636 | hinge, rotate Z 0–110° |
| laptop | 1,048 | static |
| laptop_lid | 40 | hinge, rotate X 0–110° |
| rent_notice | 12 | static (wall) |
| utility_bill | 12 | picked up |

### pos

| part | tris | motion |
| --- | --- | --- |
| pos_terminal | 510 | static (swivel) |
| pos_drawer | 308 | slide −Y 0–300 |
| card_reader | 3,808 | picked up |
| receipt_printer | 108 | static |
| receipt_paper | 12 | slide +Z 0–100 |
| order_ticket | 96 | picked up |
| ticket_rail | 140 | static |
| menu_stand | 60 | static |
| queue_post | 364 | static |
| queue_rope | 1,646 | static |
| service_bell | 1,432 | picked up |
| serving_tray | 264 | picked up |
| tray_stand | 1,132 | static |
| cup_carrier | 568 | picked up |
| condiment_caddy | 200 | static |
| straw_caddy | 660 | static |

### counter

| part | tris | motion |
| --- | --- | --- |
| bar_counter_l | 8,482 | static |
| bar_stool_back | 2,594 | static |
| bar_stool_high | 2,288 | static |

### till

| part | tris | motion |
| --- | --- | --- |
| cash_drawer | 144 | static |
| cash_drawer_tray | 1,288 | slide −Y 0–300 |
| tablet | 72 | follows stand; lift out |
| tablet_stand | 680 | rotate Z 0–180 (swivel) |
| qris_stand | 6,796 | static |
| edc_terminal | 3,898 | lift 0–300 |
| edc_card | 182 | slide −Y 0–60 |

### seat

| part | tris | motion |
| --- | --- | --- |
| chair_bistro | 2,552 | static |
| chair_lounge | 784 | static |
| chair_rattan | 454 | static |
| chair_shell | 492 | static |
| sofa_armless_2 | 330 | static |
| sofa_armless_3 | 1,232 | static |
| sofa_banquette | 778 | static |
| sofa_module | 132 | static |

### table

| part | tris | motion |
| --- | --- | --- |
| table_bistro_marble | 1,136 | static |
| table_coffee | 912 | static |
| table_high | 2,090 | static |
| table_oval | 1,196 | static |
| table_rect_4 | 176 | static |
| table_square_2 | 992 | static |

### plants

| part | tris | motion |
| --- | --- | --- |
| plant_cactus | 384 | static |
| plant_cactus_foliage | 1,494 | static |
| plant_fiddle | 384 | static |
| plant_fiddle_foliage | 6,310 | static |
| plant_herb | 28 | static |
| plant_herb_foliage | 2,276 | static |
| plant_monstera | 720 | static |
| plant_monstera_foliage | 9,598 | static |
| plant_olive | 28 | static |
| plant_olive_foliage | 2,424 | static |
| plant_pothos | 384 | static |
| plant_pothos_foliage | 5,688 | static |
| plant_snake | 384 | static |
| plant_snake_foliage | 1,080 | static |
| plant_succulent | 384 | static |
| plant_succulent_foliage | 2,088 | static |
| planter_trough | 28 | static |
| planter_trough_foliage | 210 | static |

### decor

| part | tris | motion |
| --- | --- | --- |
| book_rack | 12,978 | static |
| book_stack | 408 | picked up |
| menu_chalkboard | 76 | static (wall) |
| menu_chalkboard_tall | 64 | static (wall) |
| tissue_box | 160 | static |
| tissue_box_tuft | 3,360 | pull +Z 0–150 |
| tissue_popup | 3,360 | pull +Z 0–150 |
| tissue_popup_holder | 156 | static |
| vase | 512 | picked up |
| wall_clock | 1,694 | static (wall) |
| wall_clock_hand_h | 12 | rotate Y 0–360 |
| wall_clock_hand_m | 12 | rotate Y 0–360 |

### games

| part | tris | motion |
| --- | --- | --- |
| onu_box | 2,190 | static decor |
| onu_cards | 134 | static decor |
| stack_tower_box | 1,022 | static decor |
| stack_tower | 1,244 | static decor |
| card_box_red | 1,284 | static decor |
| card_box_black | 1,284 | static decor |
| playing_cards_fan | 402 | static decor |
| chess_board | 3,494 | static decor |

### rack

| part | tris | motion |
| --- | --- | --- |
| wall_rack_cup | 248 | static (wall) |
| wall_rack_grid | 5,774 | static (wall) |
| wall_rack_mug | 1,214 | static (wall) |
| wall_rack_peg | 1,258 | static (wall) |
| wall_rack_pipe | 1,568 | static (wall) |
| wall_shelf_floating | 44 | static (wall) |

### lights

| part | tris | motion |
| --- | --- | --- |
| floor_lamp | 2,470 | static |
| floor_lamp_bulb | 352 | unscrew Z 0–360 |
| pendant_cage | 2,712 | hangs from z=0 at ceiling |
| pendant_cage_bulb | 352 | unscrew Z 0–360 |
| pendant_globe | 2,488 | hangs from z=0 at ceiling |
| pendant_globe_bulb | 352 | unscrew Z 0–360 |
| spot_head | 488 | yaw Z 0–360, tilt X 0–90 |
| spot_recessed | 768 | hangs from z=0 at ceiling |
| spot_recessed_lens | 92 | lifted to replace |
| spot_track | 214 | hangs from z=0 at ceiling |
| table_lamp | 1,604 | picked up |
| table_lamp_bulb | 352 | unscrew Z 0–360 |
| wall_sconce | 700 | static (wall) |
| wall_sconce_bulb | 352 | unscrew Z 0–360 |

### room

| part | tris | motion |
| --- | --- | --- |
| baseboard | 28 | static (tileable) |
| ceiling_panel | 460 | static (ceiling, z=0) |
| column_round | 1,020 | static (tileable) |
| floor_checker | 204 | static (tileable) |
| floor_concrete | 28 | static (tileable) |
| floor_wood | 252 | static (tileable) |
| partition_half | 56 | static (tileable) |
| partition_half_glass | 12 | static (tileable) |
| wall_brick | 5,034 | static (tileable) |
| wall_corner | 28 | static (tileable) |
| wall_tile | 3,516 | static (tileable) |
| wall_wainscot | 132 | static (tileable) |
| wall_wainscot_window | 224 | static (tileable) |

`bar_counter_l` seat anchors (4 stools) are listed in [SPEC.md](SPEC.md#counter--l-bar-with-customer-seating);
they are in authored coordinates, so subtract the template's bbox centre after re-centring.

## Engine hand-off

- Load each `public/<batch>.glb` with `GLTFLoader`; each named mesh is a
  template — `.clone()` to spawn.
- Sculta bakes positions into vertices: **re-centre each template on load**.
- Set `scene.environment` (e.g. `RoomEnvironment`) — without it the metallic
  materials render black.
- Fill levels: scale `*_coffee` / `*_milk` / `*_foam` / `*_water` parts on Y
  from their base; they are modelled at full fill.
- Reference loader with re-centring: `../game-test/src/main.js`.
- Unity (`unity/MyCoffeeShop`, glTFast): each `Assets/Models/<batch>.glb` imports as a prefab
  whose mesh children carry the SPEC part names (positions still baked: re-centre the same way).
  glTFast maps Sculta `(x, y, z)` mm to Unity `(-x, z, -y)` m, so fronts face +Z and handles −X.
- Pivot comments are the authority for joints: build a `THREE.Object3D` pivot
  at the stated point/axis and parent the mesh to it.
