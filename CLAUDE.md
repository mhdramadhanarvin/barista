# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## What this is

3D asset pack for a stylized-realistic coffee-shop barista game, authored in the **Sculta** DSL (sibling repo `../sculta`, binary `../sculta/target/release/sculta` v0.4.6, or `npx -y sculta-3d`). No game code here — only asset sources, generated outputs and docs. `unity/MyCoffeeShop` is a Unity 6000.7 URP project that imports the GLBs (glTFast) into `Assets/Models` and lays them out in `Assets/Scenes/Showroom.unity`. `.github/workflows/unity-build.yml` builds it (Linux + Android APK) on manual dispatch or `v*` tags.

## Docs map (read before working)

| need | file |
| --- | --- |
| The game's goals (8 shop-management mechanics) and the 3D objects each still needs | `docs/GAMEPLAY.md` |
| What an asset must be: exact part names, dimensions, materials, motions | `docs/SPEC.md` (one `##` section per batch) |
| Authoring rules (original Master Prompt), `.sculta` primer, change/add workflow, lint codes, rules learned | `docs/AUTHORING.md` |
| Built part tables (tris, motion) + engine hand-off | `docs/PARTS.md` |
| Material values (single source) | `assets/_palette.sculta` |
| Per-part reasoning (dimensions, lanes, why) | comments in `assets/<b>.sculta` |

Before any geometry change, read `docs/AUTHORING.md` → "Authoring rules" and "Rules learned while building". They encode lint constraints that cost many failed builds to discover.

## Commands

```bash
./build.sh                 # build all batches (stops on first failure)
./build.sh espresso        # one batch (also copies each GLB to unity/MyCoffeeShop/Assets/Models/ when that folder exists)
./preview.sh [batch]       # build, then serve viewer.html on :8000 for visual review
SCULTA=/path/to/sculta ./build.sh

S=../sculta/target/release/sculta
$S lint --json --unit mm assets/<b>.sculta          # must report clean
$S eval --json --scene --unit mm assets/<b>.sculta  # per-part tris / watertight / components / bbox
$S inspect --json public/<b>.glb                    # merged-mesh features (does NOT list node names)
python3 -c "import json,struct,sys;b=open(sys.argv[1],'rb').read();n=struct.unpack('<I',b[12:16])[0];print(sorted(x['name'] for x in json.loads(b[20:20+n])['nodes']))" public/<b>.glb  # exported node names
$S spec [--topic scene|deform|curves|uv|remesh]     # DSL reference
```

Batches: `bar tools manual espresso cups beans` (drink layer) + `furn clean pos stock staff promo people shop` (shop-management layer, see `docs/GAMEPLAY.md`) + `counter till seat table plants decor rack lights room` (shop upgrade round 2: L bar, till, furniture/plant/lamp variants, room kit). `build.sh` writes `public/<b>.glb`, `assets/<b>_preview.png`, `assets/<b>_blueprint.svg` (gitignored) and `/tmp/<b>_eval.log`. Look at the preview PNG after geometry changes — lint doesn't catch visual mistakes.

## Acceptance bar (every batch, every change)

- `./build.sh` exits 0 (every part watertight under `--strict`).
- Lint: zero `FLOATING_SHELL`, `THIN_WALL`, `PART_INTERSECTION`, `GRAZING_GAP`. `FlushContact` is fine.
- Every part `components=1`; every part name in `docs/SPEC.md` present in the GLB.
- Palette drift check prints nothing (command in `assets/_palette.sculta` header).
- Comment-only edits: per-part `eval --json` output must be byte-identical before/after.

## Cross-file conventions

- **Palette is pasted, not imported.** `assets/_palette.sculta` holds 47 `def M_<name>(m)` macros; each batch carries a verbatim copy. Change it there, then paste into every batch.
- **Batch file layout:** standard header (spec section, exported parts, X lanes, conventions) → `units("mm")` → palette → one `# === NAME (X offset = N mm) ===` section per asset. Keep header lanes and banners in sync with the `*_X` / `*_OFF` constants.
- **Lanes:** each asset in its own +X lane, ≥50 mm gaps. Check lane collisions when adding assets.
- **Axes:** mm, Z-up, fronts −Y, handles +X. Origin = bottom-centre of footprint (except `bar_pendant_lamp`: top of cable).
- **Exports:** `name = ...` → GLB node; `_name` → helper, not exported. Liquids/foam/grounds are separate parts at full fill.
- **PIVOT:** every exported part has a `# PIVOT: <point> AXIS: <axis> MOTION: <motion> <range>` (or `none (...)`) line directly above it.
- **Build at origin, move once.** Positions bake into vertices; moving only some sub-shapes caused past `FLOATING_SHELL` bugs.
- **When parts change:** update `docs/PARTS.md` tables and the batch header's part list.

## Top gotchas (full list: docs/AUTHORING.md)

- Separate parts: 2–3 mm air or exact flush. ~0.1–0.5 mm gap → `GRAZING_GAP`.
- Sealed interior cavity or a sub-shape buried inside a solid = extra shell. Vent lids; detail must straddle the surface.
- Unions need 0.5–1 mm volume overlap. Union first, then cut bores.
- Walls < ~3 mm → `THIN_WALL` (scales with part size). Author vessel inner walls in one closed `revolve`.
- Comprehensions: only `for i in range(n)`; no tuple unpacking, literal-list iteration, indexing or list concat.
- `cos`/`sin` take radians; `rot=` takes degrees.
