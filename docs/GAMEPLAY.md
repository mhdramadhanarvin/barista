# Gameplay goals and the assets they need

Read this before choosing the next batch. It records **what the game is**, and maps each
mechanic to the 3D objects it needs. The first six batches cover the "make the drink" layer;
eight more (`furn clean pos stock staff promo people shop`) cover running the shop, and nine
round-2 batches (`counter till seat table plants decor rack lights room`) add bar seating, a tablet
till and upgrade variants. Every object in the `need` column below is now built.

Binding asset detail (exact names, dimensions, materials) lives in [SPEC.md](SPEC.md) once a
batch is built. This file is the roadmap; a row here is a proposal, a SPEC section is a
contract.

## The game

A mobile coffee-shop management game. The player is the owner: takes orders, serves them,
buys stock from distributors, hires baristas, keeps the shop clean, watches money, runs
promotions, and grows the shop. The current pack models the bar, the tools, five brew
methods, the espresso station, the serveware and the consumables — everything an owner
touches *while making coffee*. The eight management batches add what an owner touches
*while running the shop*: furniture, cleaning kit, till and queue, deliveries, staff and money
props, promotion props, the shop shell, and three riggable characters.

## Mechanic → asset matrix

`have` lists parts from the first six batches. `need` lists what each mechanic was missing;
all of it is now built in the management batches (exact names and sizes in [SPEC.md](SPEC.md)).
Renames on build: `cash_drawer` → reuse `pos_drawer`; `cup_sleeve` → `cup_sleeve_stack`;
`cafe_planter` gained `cafe_planter_foliage`; `cafe_door` got `cafe_door_frame`; `window_frame`
got `window_glass`; `ceiling_light` got `ceiling_light_bulb`; `laptop` got `laptop_lid`;
`customer_a/b/c` became one `customer` body tinted in the engine.

### 1. Manage ordering

| have | need |
| --- | --- |
| `bar_menu_board` (blank chalk face), `bar_counter` (order surface) | `pos_terminal`, `pos_drawer` (slides), `card_reader`, `receipt_printer`, `receipt_paper`, `order_ticket`, `ticket_rail`, `menu_stand`, `queue_post`, `queue_rope`, `service_bell` |

### 2. Serving orders

| have | need |
| --- | --- |
| `demitasse` + saucer, `cappuccino_cup` + saucer, `latte_glass`, `iced_glass`, `mug`, `takeaway_cup` + `takeaway_lid`, `teaspoon`, `milk_pitcher`, `shot_glass`, all `*_coffee` / `*_milk` / `*_foam` fills | `serving_tray`, `tray_stand`, `cup_carrier`, `napkin_holder`, `condiment_caddy`, `straw_caddy` |

Drink states need no new meshes: fill-level parts scale on Y, `takeaway_lid` lifts, every cup
is a template to `.clone()`.

### 3. Manage stock (buy coffee and milk from a distributor)

| have | need |
| --- | --- |
| `bean_bag`, `milk_carton`, `bean_jar` + lid + beans, `filter_stack`, `coffee_bean_*` | `coffee_sack` (jute, 30–60 kg), `milk_crate`, `delivery_box`, `storage_rack`, `stock_bin`, `syrup_bottle`, `cup_sleeve`, `napkin_stack` |

### 4. Manage baristas (salary, bonuses)

| have | need |
| --- | --- |
| — | `barista` (riggable, see [Characters](#characters)), `apron`, `nametag`, `time_clock`, `schedule_board`, `locker` + `locker_door`, `wage_envelope`, `calculator` |

### 5. Clean customer desks after they leave

| have | need |
| --- | --- |
| `bar_sink`, `bar_knockbox`, `bar_towel`, `bar_drip_rinser`; a dirty table is composed from `mug` / `demitasse` + `demitasse_saucer` + `teaspoon` + a `*_coffee` fill | `trash_bin` + `trash_bin_lid`, `bus_tub`, `dish_rack`, `cleaning_rag`, `spray_bottle`, `broom`, `dustpan`, `mop`, `mop_bucket`, `wet_floor_sign` |

### 6. Manage revenue (income, operational, rent)

| have | need |
| --- | --- |
| — | `cash_register`, `cash_drawer`, `bill_stack`, `coin_stack`, `ledger`, `safe` + `safe_door`, `laptop`, `rent_notice`, `utility_bill` |

Money values, rent and prices are data, not geometry — see [Not 3D](#not-3d).

### 7. Manage promotion (paid influencer engagement)

| have | need |
| --- | --- |
| `bar_menu_board` (blank chalk face), `bean_bag` (blank label panel) — both ready for in-game textures | `smartphone`, `camera`, `ring_light`, `promo_poster`, `flyer_stack`, `a_frame_sign`, `banner_stand`, `influencer` (see [Characters](#characters)) |

### 8. Upgrade the shop (chairs, tables, coffee variants)

| have | need |
| --- | --- |
| `bar_stool`, `bar_counter`, `bar_backshelf`, `bar_pendant_lamp`, `bar_floor_tile`, `bar_menu_board` | `cafe_table`, `cafe_chair`, `cafe_bench`, `cafe_sofa`, `cafe_rug`, `cafe_planter`, `display_case`, `wall_art_1`, `wall_art_2`, `wall_panel`, `cafe_door`, `window_frame`, `ceiling_light`, `exterior_sign` |

Upgrade tiers (e.g. a cheap chair vs a premium chair) can be material/colour variants of one
mesh — the palette already has oak, walnut, marble, paint and cloth macros. New *coffee
variants* are recipes plus existing cups, not new geometry.

## Characters

Built in `people` (layout from `../game-test/human.sculta`, re-authored in mm): 10 riggable
segments per character, joints and pivots in [SPEC.md](SPEC.md#people--characters).

| character | role | variations |
| --- | --- | --- |
| `barista` | staff, behind the bar | uniform + `apron`, `nametag` |
| `customer` | walk in, order, sit, leave | one body; variants are engine-side tints |
| `influencer` | promo visit (mechanic 7) | phone/camera prop, distinct outfit |

Customers ride on existing furniture (`cafe_chair`, `cafe_bench`, `cafe_sofa`), so the
furniture batch comes first.

## Management batches (all built)

Same layout as the first six batches: one `<b>.sculta`, own X lanes, palette copy, PIVOT
comments, `public/<b>.glb`. Effort is a rough part count, not a schedule.

| # | batch | parts | unblocks | notes |
| --- | --- | --- | --- | --- |
| 1 ✔ | `furn` | 13 | 8, 5, 2 | furniture first — customers, cleanup and upgrades all need it |
| 2 ✔ | `clean` | 11 | 5 | mostly simple shapes; one hero (`mop_bucket`) |
| 3 ✔ | `pos` | 16 | 1, 2, 6 | front-of-house props; small parts, low tris |
| 4 ✔ | `stock` | 9 | 3 | sacks/crates/boxes reuse `paper_kraft`; `storage_rack` is the hero |
| 5 ✔ | `staff` | 18 | 4, 6 | props + a person-sized `locker`; `safe` is the hero |
| 6 ✔ | `promo` | 7 | 7 | `ring_light` and `smartphone` are the visible props |
| 7 ✔ | `people` | 3 rigs (30 parts) | 1, 2, 4, 7 | largest risk: rigging, not modelling |
| 8 ✔ | `shop` | 9 | 8 | wall/door/window shell; potentially tileable |

Built batches (✔) have a binding section in [SPEC.md](SPEC.md); actual part names there win over
the proposed names in the matrix above.

## Shop upgrade round 2 (all built)

Thirteen requests after the first management round. Each maps to new parts; the originals
(`bar_counter`, `pos_terminal`, `pos_drawer`, `cafe_*`) stay as the base tier.

| # | request | batch | parts |
| --- | --- | --- | --- |
| 1 | Customers sit at the bar (4 seats) and talk to the barista; bigger L-shaped, rounded counter | `counter` | `bar_counter_l` (raised customer ledge 1100 H, knee overhang, foot rail, 4 `# SEAT:` anchors), `bar_stool_high`, `bar_stool_back` |
| 2 | Cashier tablet on a stand | `till` | `tablet_stand` (swivels to the customer), `tablet` |
| 3 | Wall board to write the menu on | `decor` | `menu_chalkboard`, `menu_chalkboard_tall` (blank chalk faces) |
| 4 | Decoration, e.g. a book rack | `decor` | `book_rack`, `book_stack`, `vase`, `wall_clock` (+ hands) |
| 5 | Desk plants and container plants | `plants` | 5 desk/shelf plants, 3 floor plants, 1 hedge trough (pot + `_foliage` each) |
| 6 | Wall racks | `rack` | `wall_shelf_floating`, `wall_rack_pipe`, `wall_rack_peg`, `wall_rack_mug`, `wall_rack_grid`, `wall_rack_cup` |
| 7 | Coffee-shop environment | `room` | tileable floors, walls, corner, column, baseboard, ceiling panel, half partition (+glass); the engine lays the room out |
| 8 | Armless sofa variants | `seat` | `sofa_armless_2`, `sofa_armless_3`, `sofa_module`, `sofa_banquette` |
| 9 | Lamp variants incl. spotlights | `lights` | track spot (+`spot_head`), recessed spot, globe and cage pendants, sconce, arc floor lamp, table lamp (+ bulbs) |
| 10 | Chair/table variants beyond wood, oval and rectangle tables | `seat`, `table` | `chair_bistro`, `chair_rattan`, `chair_shell`, `chair_lounge`; `table_oval`, `table_rect_4`, `table_square_2`, `table_high`, `table_coffee`, `table_bistro_marble` |
| 11 | Pop-up / facial tissue holders | `decor` | `tissue_popup_holder` + `tissue_popup`, `tissue_box` + `tissue_box_tuft` (tufts pull +Z) |
| 12 | Cash drawer for money | `till` | `cash_drawer` + `cash_drawer_tray` (5 note slots with clips, 8 coin cups, slides −Y) |
| 13 | Indonesian payment: QRIS stand + EDC | `till` | `qris_stand`, `edc_terminal`, `edc_card` |

Round 2 extended the palette by 12 macros (leaf, leather, velvet, rattan, brick, concrete,
charcoal paint, acrylic white, plastic red/yellow/green), so the variants differ by material as well as shape.

## Adding a batch

1. Author `assets/<b>.sculta` following [AUTHORING.md](AUTHORING.md) (rules + lint table).
2. Add the binding section to [SPEC.md](SPEC.md) — names, dimensions, materials, motions.
3. Add `<b>` to the default list in `build.sh`, `BATCHES` in `viewer.html`, and the drift loop in `assets/_palette.sculta`.
4. Run `./build.sh <b>`, then `./preview.sh <b>` and check it in the viewer.
5. Add the row to the README batch table and the tables in [PARTS.md](PARTS.md).

Mark the batch row above ✔ once it is built.

## Not 3D

These belong to game design and code, not this repo — listed so the boundary is explicit:

- Order contents, recipes, prices, rent, salaries, bonuses, promo cost and reach.
- Stock quantities, delivery schedules, supplier stats.
- Revenue/expense ledgers and their UI.
- Any text on a chalkboard, poster, label or screen: the meshes ship blank; the engine
  textures them.
