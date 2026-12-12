# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## What this is

3D asset pack for a barista game, authored in the **Sculta** DSL (sibling repo `../sculta`, binary `../sculta/target/release/sculta`, v0.4.6). There is no game/engine code here. Only asset sources, generated outputs and docs. Not a git repo.

- `PROMPTS.md` is the **spec**. It contains:
  - the Master Prompt, with conventions and the exact material palette
  - the real-world scale table
  - one section per batch (§3.1–3.6) listing the exact part names, dimensions, materials and motions
  - the revision prompt format and the engine hand-off notes

  Part names and palette values must match it exactly.
- `assets/<batch>.sculta` is the source. There are six batches: `bar tools manual espresso cups beans`. Comments in these files are the per-part documentation, including X offsets, dimensions and the reasons behind geometry choices.
- `README.md` holds the project flow, the "Reading a .sculta file" primer, the "Changing or adding an asset" workflow, the lint-code table, the per-part tables (tris and motion) and the engine hand-off. Update its tables when parts change.
- Every batch file opens with a standard header: spec section, exported parts, X lanes and conventions. Keep it in sync when you add parts or lanes. Every exported part has a `# PIVOT:` line directly above it.

## Commands

```bash
./build.sh                 # build all six batches (stops on first failure)
./build.sh espresso        # one batch
SCULTA=/path/to/sculta ./build.sh

S=../sculta/target/release/sculta
$S lint --json --unit mm assets/<b>.sculta          # must report clean
$S eval --json --scene --unit mm assets/<b>.sculta  # per-part tris / watertight / components / bbox
$S inspect --json public/<b>.glb                    # verify exported node names
$S spec [--topic scene|deform|curves|uv|remesh]     # DSL reference
```

`build.sh` runs `eval --strict --critique --scene` for each batch. It writes:
- `public/<b>.glb`
- `assets/<b>_preview.png` (quad view)
- `assets/<b>_blueprint.svg`
- `/tmp/<b>_eval.log`

Look at the preview PNG after geometry changes: lint does not catch visual mistakes.

## Acceptance bar (every batch, every change)

- `build.sh` exits 0, meaning every part is watertight under `--strict`.
- Lint shows zero `FLOATING_SHELL`, `THIN_WALL`, `PART_INTERSECTION` and `GRAZING_GAP`. `FlushContact` is fine.
- Every part has `components=1`, and every part name listed in PROMPTS.md is present in the GLB.

## Architecture / conventions that span files

- **Palette is pasted, not imported.** `assets/_palette.sculta` is the master list of 39 `def M_<name>(m) = m | mat(...)` macros. Each batch file carries a verbatim copy. Changing a value means editing `_palette.sculta` plus all six batch files, and they must stay identical.
  - Some older code (parts of `tools.sculta`) uses inline `mat("name", ...)` with the same values. That is allowed only when the values match the palette.
- **Scene layout:** every asset in a batch sits in its own lane along +X, with gaps of at least 50 mm. Each section header comments its X offset, and lanes are tracked in the file header. Check for lane collisions when adding assets. Example: the moka pot moved to `MX=2300` because it overlapped the AeroPress.
- **Axes:** units are mm, Z is up, fronts face −Y and handles point +X.
- **Named top-level bindings become GLB nodes.** Names starting with `_` are helpers and are not exported. Liquids, foam, grounds and crema are separate parts modelled at full fill.
- **Movable parts** carry `# PIVOT: <point> AXIS: <axis> MOTION: <rotate|slide|lift> <range>`. The engine reads these as joint specs.
- **Positions are baked into vertices.** Build each sub-shape at the origin, then `move()` the whole union once. Moving only some sub-shapes caused the past FLOATING_SHELL bugs.

## Sculta gotchas (full list in README "Rules learned while building")

- Separate parts need 2–3 mm of air, or exact flush contact. A gap around 0.1–0.5 mm triggers `GRAZING_GAP` or an intersection.
- A sealed interior cavity counts as an extra shell. So does a sub-shape buried fully inside a solid. Vent lids, and make detail straddle the surface.
- Unions need at least 0.5–1 mm of volume overlap. Union first, then cut bores.
- Walls under about 3 mm read as `THIN_WALL`, because the threshold scales with part size. For vessels, author the inner wall as the return leg of a single closed `revolve` profile instead of using `shell()`.
- Comprehensions only accept `for i in range(n)`. There is no tuple unpacking, no iterating a literal list, no indexing inside expressions, and no list concatenation. Chain `| cut(a) | cut(b)` instead.
- `cos`/`sin` take radians, while `rot=` takes degrees.
