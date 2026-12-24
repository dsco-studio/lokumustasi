#!/bin/bash
# lu.dll: oyunun GERCEK kodu (Scripts/**/*.cs) + kucuk Unity taklidi (Mini*.cs) + surucu. Unity gerekmez. Kullanim: derle.sh [cikti klasoru]
cd "$(dirname "$0")"; S=../../../LokumUstasi/Assets/LokumUstasi/Scripts; O=${1:-/home/claude/lk3d/mini_out}; mkdir -p $O
CSC=$(ls /usr/lib/dotnet/sdk/*/Roslyn/bincore/csc.dll | head -1); RT=$(ls -d /usr/lib/dotnet/shared/Microsoft.NETCore.App/8.* | head -1)
REFS=""; for f in $RT/*.dll; do case $(basename $f) in Microsoft.VisualBasic*|*Native*) ;; *) REFS="$REFS -r:$f";; esac; done
dotnet $CSC -nologo -noconfig -nostdlib -optimize+ -langversion:9.0 -target:exe -define:LU_MINI -nowarn:0162,0168,0169,0219,0414,0649,0108,0114,0660,0661,0067,1998,4014,0618 $REFS -out:$O/lu.dll Mini.cs MiniUI.cs Surucu.cs $(ls $S/*.cs $S/Gor/*.cs) 2>&1 | grep -v warning | sort -u | head -${2:-60}
printf '{"runtimeOptions":{"tfm":"net8.0","framework":{"name":"Microsoft.NETCore.App","version":"%s"}}}' "$(basename $RT)" > $O/lu.runtimeconfig.json; ls -la $O/lu.dll 2>/dev/null | awk '{print $5}'
