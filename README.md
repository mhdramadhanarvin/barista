# Barista game — 3D asset pack

Twenty-three batches (321 parts) built with [Sculta](../sculta) from the asset specification in
[docs/SPEC.md](docs/SPEC.md): six for making drinks, eight for running the shop (the game's
management mechanics, see [docs/GAMEPLAY.md](docs/GAMEPLAY.md)), and nine shop-upgrade batches
(L bar with seating, till, furniture/plant/lamp variants, wall racks, room kit). Every batch is watertight
(`--strict`, exit 0) and lint-clean.

## How the project fits together

```
docs/SPEC.md                  part names, sizes, materials, motions (source of truth)
docs/AUTHORING.md             authoring rules + Sculta lessons
  │
  ▼
assets/<batch>.sculta         Sculta source, one file per batch (code + per-part comments)
assets/_palette.sculta        47 material macros, pasted verbatim into every batch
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

## Build

Needs the Sculta binary from the sibling repo `../sculta`.

```bash
./build.sh              # all batches
./build.sh cups         # one batch
SCULTA=/path/to/sculta ./build.sh   # override the binary
../sculta/target/release/sculta lint --json --unit mm assets/cups.sculta   # must be clean
```

Each batch writes `public/<b>.glb`, `assets/<b>_preview.png` (quad render) and
`assets/<b>_blueprint.svg` (gitignored). A non-zero exit means a part is not watertight.

## Preview in the browser

```bash
./preview.sh            # build all, then serve http://localhost:8000/viewer.html
./preview.sh cups       # build one batch
```

`viewer.html` orbits any part in 3D, lists every GLB part with its material, triangle
count and real size in mm, and lets you hide parts (uncheck the liquid to see inside a
cup) or click one to frame it. Use it — not just the preview PNG — to check proportion
and missing detail against [docs/SPEC.md](docs/SPEC.md). Needs only Python 3; Three.js
comes from a CDN.

## Unity

`unity/MyCoffeeShop` is a Unity 6000.7.0f1 URP 3D project (open with `unity open unity/MyCoffeeShop`).
glTFast imports every `public/<batch>.glb` from `Assets/Models/` as a prefab whose mesh children
carry the SPEC part names; `./build.sh` refreshes those copies. `Assets/Scenes/Showroom.unity` lays
out all 23 batches in rows, fronts facing +Z, under ACES tonemapping, bloom and vignette.

CI (`.github/workflows/unity-build.yml`, GameCI) builds a Linux player and a debug-signed Android APK:
Actions → "Unity build" → Run workflow, or push a `v*` tag (which also publishes a GitHub Release).
Download `MyCoffeeShop-linux-x86_64.tar.gz` / `MyCoffeeShop-android.apk` from the run's Artifacts.
Needs repo secrets `UNITY_EMAIL`, `UNITY_PASSWORD` (account with 2FA off): GameCI takes a Personal seat
online and returns it after the build. Don't set `UNITY_LICENSE` — Unity rejects Personal `.ulf` files
(`TimeStamp validation failed`).

## Batches

| batch | file | parts | tris | notes |
| --- | --- | --- | --- | --- |
| bar | `bar.sculta` | 15 | 8,826 | counter, back shelf, stool, knockbox, tamp mat, menu board, pendant lamp, floor tile |
| tools | `tools.sculta` | 13 | 16,336 | kettle (hero), scale, hand grinder, thermometer, bar spoon, towel, timer |
| manual | `manual.sculta` | 35 | 26,882 | V60, phin, French press, AeroPress, moka pot (5 methods) |
| espresso | `espresso.sculta` | 27 | 24,188 | 2-group machine (hero), portafilter, tamper, distributor, milk pitcher, shot glass, grinder (hero) |
| cups | `cups.sculta` | 20 | 16,736 | demitasse, cappuccino, latte glass, iced glass, mug, takeaway, teaspoon |
| beans | `beans.sculta` | 15 | 11,764 | 4 bean variants, bag, jar (+lid, +beans), grounds, puck, filters, milk, sugar, condensed milk |
| furn | `furn.sculta` | 13 | 4,120 | café table, chair, bench, sofa, rug, planter, display case (+glass), wall art, table number, napkin holder |
| clean | `clean.sculta` | 11 | 5,754 | trash bin (+lid), bus tub, dish rack, rag, spray bottle, broom, dustpan, mop, mop bucket, wet-floor sign |
| pos | `pos.sculta` | 16 | 11,308 | POS terminal, cash drawer, card reader, receipt printer, tickets, menu stand, queue post/rope, bell, tray, tray stand, carriers |
| stock | `stock.sculta` | 9 | 6,464 | coffee sack, milk crate, delivery box, storage rack, stock bin (+lid), syrup bottle, cup sleeves, napkins |
| staff | `staff.sculta` | 18 | 5,658 | apron, nametag, time clock, schedule board, locker, cash register, safe, laptop, money, ledger, bills |
| promo | `promo.sculta` | 7 | 5,396 | smartphone, camera, ring light, poster, flyers, A-frame sign, roll-up banner |
| people | `people.sculta` | 30 | 11,314 | barista, customer, influencer — 10 riggable segments each |
| shop | `shop.sculta` | 9 | 9,474 | wall panel, door (+frame), window (+glass), ceiling light (+bulb), exterior sign, awning |
| counter | `counter.sculta` | 3 | 20,122 | L-shaped bar with rounded corner, raised customer ledge, foot rail, 4 seat anchors; high stool, back stool |
| till | `till.sculta` | 4 | 2,184 | cash drawer (+note/coin tray), swivel tablet stand, tablet |
| seat | `seat.sculta` | 8 | 6,754 | armless 2- and 3-seat sofas, sofa module, booth banquette; bistro, rattan, shell and lounge chairs |
| table | `table.sculta` | 6 | 6,502 | oval, rectangle, square, bar-height, coffee and marble bistro tables |
| plants | `plants.sculta` | 18 | 33,892 | 9 plants (pot + foliage): succulent, cactus, snake plant, pothos, herbs, fiddle-leaf, monstera, olive, hedge trough |
| decor | `decor.sculta` | 12 | 11,394 | wall chalkboards (wide, tall), book rack, book stack, pop-up and facial tissue holders (+tufts), vase, wall clock (+hands) |
| rack | `rack.sculta` | 6 | 10,106 | floating shelf, pipe shelf, peg rail, mug rack, wire grid, cup shelf |
| lights | `lights.sculta` | 14 | 14,600 | track spot (+head), recessed spot, globe and cage pendants, wall sconce, arc floor lamp, table lamp (+bulbs) |
| room | `room.sculta` | 12 | 13,884 | tileable floors (wood, concrete, checker), walls (brick, wainscot, tile), corner, column, baseboard, ceiling panel, half partition (+glass) |

Layout: assets sit side by side along **+X** with ≥50 mm gaps. X offsets are
commented per asset. The engine re-centres each template on load (Sculta bakes
positions into vertices).

## Conventions

- **Units** mm, **Z-up**, fronts face **−Y**, handles **+X**.
- `name = ...` exports a GLB node (a game object); `_name` is a helper, never exported.
- Liquids, foam and grounds are separate parts modelled at full fill.
- Materials come only from `assets/_palette.sculta` (pasted verbatim into each batch).
- Every exported part has a `# PIVOT:` comment saying how the engine should rig it.

## Documentation

| doc | read it for |
| --- | --- |
| [docs/GAMEPLAY.md](docs/GAMEPLAY.md) | the game's eight mechanics, and which 3D objects each still needs |
| [docs/SPEC.md](docs/SPEC.md) | what each asset must be: part names, dimensions, materials, motions |
| [docs/AUTHORING.md](docs/AUTHORING.md) | reading `.sculta`, change/add workflow, lint codes, authoring rules, lessons learned |
| [docs/PARTS.md](docs/PARTS.md) | every built part with tris + motion, engine hand-off |
| `assets/<b>.sculta` | per-part comments: dimensions, X lanes, why each geometry choice was made |
| [CLAUDE.md](CLAUDE.md) | guidance for Claude Code sessions |
