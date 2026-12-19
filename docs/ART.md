# Art direction & surface textures

Style: warm tropical kopi shop; light-realistic PBR; soft afternoon light; target mid-range Android, 1K textures.

## Colour & material rule

The palette (`assets/_palette.sculta`) owns colour, roughness and metallic. Textures add only luminance detail and normal detail; they never tint the surface. Baked AO vertex colour (`COLOR_0`) multiplies on top. Formula:

```
albedo = _BaseColor (palette) × lerp(1, lum(tex) / lum(texMean), _Detail) × vertexColor
```

`texMean` is the texture's smallest mip, so detail averages to 1 and the palette colour remains the surface's average colour. Metallic is the palette constant. Smoothness is the palette value varied by the roughness map around its mean (`smoothness = palette − (rough − roughMean) × _RoughDetail`), so the average stays the palette value.

## Textured materials

`ShopSceneBuilder.SurfaceTile` lists the palette materials that get `Shop/SurfaceTriplanar`: tile size (m), albedo detail strength and roughness-detail strength:

| Material | Tile (m) | Detail | Rough |
| --- | --- | --- | --- |
| `oak`, `walnut` | 1.0 | 1 | 0.5 |
| `concrete` | 2.0 | 1 | 0.5 |
| `marble` | 0.8 | 1 | 0.5 |
| `brick`, `tile_terracotta` | 0.5 | 1 | 0.5 |
| `leather_brown` | 0.4 | 1 | 0.5 |
| `paper_kraft` | 0.4 | 1 | 0.5 |
| `velvet_green` | 0.3 | 1 | 0.5 |
| `rattan`, `cloth_linen`, `cloth_burgundy`, `cloth_navy`, `cloth_mustard` | 0.25 | 1 | 0.5 |
| `paper_page` | 0.2 | 0.6 | 0.5 |
| `card_white` | 0.3 | 0.3 | 0.5 |
| `steel_brushed` | 0.3 | 0.3 | 0.5 |
| `steel_polished`, `chrome`, `brass`, `aluminium_cast` | 0.5 | 0.2 | 0.3 |
| `paint_cream`, `paint_sage`, `paint_charcoal` | 1.0 | 0.35 | 0.5 |
| `plastic_black`, `bakelite` | 0.3 | 0.3 | 0.5 |
| `ceramic_white`, `ceramic_glaze_ink`, `stoneware_matte` | 0.3 | 0.3 | 0.3 |
| `grounds` | 0.3 | 1 | 0.5 |
| `rubber`, `silicone_grey` | 0.3 | 0.5 | 0.5 |
| `leaf_green`, `leaf_dark` | 0.15 | 0.5 | 0.5 |

Glass, clear plastic, emissives, liquids and foams, skin, beans, acrylic, coloured plastics, filter paper and copper stay flat: they are transparent, glowing, liquid or too small to read a texture. Metal, paint, plastic and ceramic use low detail (0.2–0.35) so the palette colour still reads. Leaves borrow Plaster001 for mottling (no CC0 leaf surface set). Static renderers project in world space (floor modules tile seamlessly); moving renderers, such as the door hinge, customer template and served cups, use object-space projection automatically (`_OBJECT_SPACE`) so the texture does not swim. Baked AO (`_VERTEX_COLOR`) is enabled only for meshes that carry a vertex colour attribute.

## UI

Runtime UI tokens live in `UiTheme` (`Assets/Scripts/UiTheme.cs`): cream, cream-deep, ink, sage, walnut,
brass, muted caption, rust/leaf fills and motion timings, derived from `assets/_palette.sculta` (`paint_cream`,
`paint_sage`, `walnut`, `brass`). The generated uGUI kit (`ShopSceneBuilder.Ui`) uses those tokens plus rounded and
icon sprites written to `Assets/Scenes/ShopScene/`. Brass is accent-only, never body text; rust/leaf are ring and
pip fills only. Run Tools → Build Shop Scene to regenerate and apply UI changes.

## Add or swap a surface texture

1. Pick a CC0 ambientCG *surface* set, not a patterned one. A modelled pattern (bricks, grooved tiles, planks) gets a surface texture such as clay or concrete, never a pattern. The set must ship `_Color`, `_NormalGL` and `_Roughness` maps.
2. Edit the heredoc in `fetch_textures.sh` to add or change the material name and asset ID.
3. Delete the old `<mat>_albedo.jpg`, `<mat>_normal.jpg` and `<mat>_rough.jpg`.
4. Run `./fetch_textures.sh` from the repo root.
5. Add the material name with `(tile, detail, rough)` to `SurfaceTile` in `unity/MyCoffeeShop/Assets/Editor/ShopSceneBuilder.cs`.
6. Rebuild with Tools → Build Shop Scene (or the batchmode `ShopSceneBuilder.Build` command), then check the captures.
