#!/usr/bin/env bash
# Downloads the CC0 ambientCG surface textures (1K JPG) used by Shop/SurfaceTriplanar into the Unity project.
# Rerunnable: skips materials already on disk. To swap a texture, change its ID, delete the two jpgs, rerun, rebuild the scene.
set -euo pipefail
cd "$(dirname "$0")"
OUT=unity/MyCoffeeShop/Assets/Textures/Surfaces
mkdir -p "$OUT"
TMP=$(mktemp -d); trap 'rm -rf "$TMP"' EXIT
while read -r mat id; do
  [ -f "$OUT/${mat}_albedo.jpg" ] && [ -f "$OUT/${mat}_normal.jpg" ] && continue
  curl -fsSL -o "$TMP/$id.zip" "https://ambientcg.com/get?file=${id}_1K-JPG.zip"
  unzip -o -q "$TMP/$id.zip" -d "$TMP/$id"
  cp "$TMP/$id"/*_Color.jpg "$OUT/${mat}_albedo.jpg"
  cp "$TMP/$id"/*_NormalGL.jpg "$OUT/${mat}_normal.jpg"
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
leather_brown Leather037
velvet_green Fabric084
paper_kraft Cardboard002
EOF
