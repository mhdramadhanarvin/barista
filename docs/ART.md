# Art direction & surface textures

Style: warm tropical kopi shop; light-realistic PBR; soft afternoon light; target mid-range Android, 1K textures.

## Colour & material rule

The palette (`assets/_palette.sculta`) owns colour, roughness and metallic. Textures add only luminance detail and normal detail; they never tint the surface. Baked AO vertex colour (`COLOR_0`) multiplies on top. Formula:

```
albedo = _BaseColor (palette) × lerp(1, lum(tex) / lum(texMean), _Detail) × vertexColor
```

`texMean` is the texture's smallest mip, so detail averages to 1 and the palette colour remains the surface's average colour. Roughness and metallic are palette constants copied from the glTFast material.

## Textured materials

`ShopSceneBuilder.SurfaceTile` lists the palette materials that get `Shop/SurfaceTriplanar` (triplanar tile size in metres):

| Material | Tile (m) |
| --- | --- |
| `oak` | 1.0 |
| `walnut` | 1.0 |
| `concrete` | 2.0 |
| `marble` | 0.8 |
| `brick` | 0.5 |
| `tile_terracotta` | 0.5 |
| `leather_brown` | 0.4 |
| `paper_kraft` | 0.4 |
| `velvet_green` | 0.3 |
| `rattan` | 0.25 |
| `cloth_linen` | 0.25 |

Other materials stay flat: metal, glass, plastic and paint have no meaningful surface texture at this scale. Static renderers project in world space (floor modules tile seamlessly); moving renderers, such as the door hinge and customer template, use object-space projection automatically (`_OBJECT_SPACE`) so the texture does not swim. Baked AO (`_VERTEX_COLOR`) is enabled only for meshes that carry a vertex colour attribute.

## Add or swap a surface texture

1. Pick a CC0 ambientCG *surface* set, not a patterned one. A modelled pattern (bricks, grooved tiles, planks) gets a surface texture such as clay or concrete, never a pattern.
2. Edit the heredoc in `fetch_textures.sh` to add or change the material name and asset ID.
3. Delete the old `unity/MyCoffeeShop/Assets/Textures/Surfaces/<mat>_albedo.jpg` and `<mat>_normal.jpg`.
4. Run `./fetch_textures.sh` from the repo root.
5. Add the material name and tile size to `SurfaceTile` in `unity/MyCoffeeShop/Assets/Editor/ShopSceneBuilder.cs`.
6. Rebuild with Tools → Build Shop Scene (or the batchmode `ShopSceneBuilder.Build` command), then check the captures.
