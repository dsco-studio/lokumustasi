#!/bin/bash
# dene.sh <cikis onek> [secenek=..] "isler": gercek oyunu calistirir, "kare X" ile dokulen her kareyi <onek>X.jpg olarak cizer
C=$1; shift; D=/home/claude/lk3d/dok3/$(basename $C)$$; mkdir -p $D; nice dotnet /home/claude/lk3d/mini_out/lu.dll $D "$@"; A=(); for k in $D/*/; do [ -f $k/sahne.json ] && A+=("$k" "$C$(basename $k).jpg"); done; [ ${#A[@]} -gt 0 ] && nice node $(dirname $0)/ciz.js "${A[@]}"; rm -r $D
