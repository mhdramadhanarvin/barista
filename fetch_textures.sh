#!/usr/bin/env bash
# Downloads the CC0 ambientCG surface textures (1K JPG) used by Shop/SurfaceTriplanar into the Unity project.
# Rerunnable: skips materials whose albedo, normal and roughness are on disk; materials sharing an ID download it once.
# To swap a texture, change its ID, delete that material's three jpgs, rerun, rebuild the scene.
set -euo pipefail
cd "$(dirname "$0")"
OUT=unity/MyCoffeeShop/Assets/Textures/Surfaces
mkdir -p "$OUT"
TMP=$(mktemp -d); trap 'rm -rf "$TMP"' EXIT
while read -r mat id; do
  [ -f "$OUT/${mat}_albedo.jpg" ] && [ -f "$OUT/${mat}_normal.jpg" ] && [ -f "$OUT/${mat}_rough.jpg" ] && continue
  if [ ! -d "$TMP/$id" ]; then
    curl -fsSL -o "$TMP/$id.zip" "https://ambientcg.com/get?file=${id}_1K-JPG.zip"
    unzip -o -q "$TMP/$id.zip" -d "$TMP/$id"
  fi
  cp "$TMP/$id"/*_Color.jpg "$OUT/${mat}_albedo.jpg"
  cp "$TMP/$id"/*_NormalGL.jpg "$OUT/${mat}_normal.jpg"
  cp "$TMP/$id"/*_Roughness.jpg "$OUT/${mat}_rough.jpg"
  echo "$mat <- $id"
done <<'EOF'
oak Wood049
walnut Wood094
concrete Concrete034
marble Marble012
brick Clay009
tile_terracotta Clay005
rattan Wicker010A
cloth_linen Fabric061
cloth_burgundy Fabric026
cloth_navy Fabric026
cloth_mustard Fabric026
paper_page Paper003
card_white Paper001
leather_brown Leather037
velvet_green Fabric084
paper_kraft Cardboard002
steel_brushed Metal009
steel_polished Metal049A
chrome Metal049A
brass Metal048A
aluminium_cast Metal032
paint_cream Plaster001
paint_sage Plaster001
paint_charcoal Plaster001
plastic_black Plastic006
bakelite Plastic006
ceramic_white Porcelain001
ceramic_glaze_ink Porcelain001
stoneware_matte Porcelain001
grounds Ground048
rubber Rubber004
silicone_grey Rubber004
leaf_green Plaster001
leaf_dark Plaster001
EOF
