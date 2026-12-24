#!/bin/bash
# NuGet'siz derleme (Unity gerekmez): bash derle.sh  ->  dotnet out/bot.dll 1 500 200   ya da   dotnet out/bot.dll dag 1 500 300 dag.txt
cd "$(dirname "$0")"
CSC=$(ls /usr/lib/dotnet/sdk/*/Roslyn/bincore/csc.dll | head -1)
RT=$(ls -d /usr/lib/dotnet/shared/Microsoft.NETCore.App/8.* | head -1)
REFS=""; for f in $RT/*.dll; do case $(basename $f) in Microsoft.VisualBasic*|*Native*) ;; *) REFS="$REFS -r:$f";; esac; done
K=../../LokumUstasi/Assets/LokumUstasi
mkdir -p out Build
dotnet $CSC -nologo -noconfig -nostdlib -optimize+ -langversion:9.0 -target:exe $REFS -out:out/bot.dll shim.cs $K/Editor/LUBot.cs $K/Scripts/LUBoard.cs $K/Scripts/LULevels.cs $K/Scripts/LULevelMaps.cs $K/Scripts/LULevelTable.cs 2>&1 | grep -v warning | head -30
V=$(basename $RT)
printf '{"runtimeOptions":{"tfm":"net8.0","framework":{"name":"Microsoft.NETCore.App","version":"%s"}}}' "$V" > out/bot.runtimeconfig.json
