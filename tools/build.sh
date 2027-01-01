#!/bin/bash
# Збирає мод у build/UKR_RU_by_Siafu.
# Запуск: bash tools/build.sh "тека, де лежить We Escaped a Twisted Game.exe"
# Потрібні .NET SDK і гра, яку хоча б раз запускали з модом: тоді в ній є тека BepInEx/interop.
set -e
cd "$(dirname "$0")/.."
game=$(cygpath -m "${1:?Вкажи теку гри}")
[ -d "$game/BepInEx/interop" ] || { echo "Немає $game/BepInEx/interop: спершу запусти гру з модом"; exit 1; }
out=build/UKR_RU_by_Siafu
mkdir -p "$out/fonts" "$out/pics"

add() { printf -- '-r:"%s"\n' "$1" >> build/refs.rsp; }
: > build/refs.rsp
for f in "$game"/dotnet/{System,Microsoft}.*.dll "$game"/dotnet/{System,mscorlib,netstandard,WindowsBase}.dll; do
  case "$f" in *Native*) ;; *) add "$f" ;; esac
done
for n in Assembly-CSharp Il2CppSystem Il2CppSystem.Core Il2Cppmscorlib Unity.InputSystem Unity.Netcode.Runtime Unity.TextMeshPro \
  UnityEngine.{AssetBundleModule,CoreModule,ImageConversionModule,InputLegacyModule,ScreenCaptureModule,TextCoreFontEngineModule,TextCoreTextEngineModule,TextRenderingModule,UI,UIModule}; do
  add "$game/BepInEx/interop/$n.dll"
done
for n in 0Harmony BepInEx.Core BepInEx.Unity.Common BepInEx.Unity.IL2CPP Il2CppInterop.Common Il2CppInterop.Runtime; do
  add "$game/BepInEx/core/$n.dll"
done

csc=$(ls -d "$(dirname "$(command -v dotnet)")"/sdk/*/Roslyn/bincore/csc.dll | sort -V | tail -1)
dotnet "$csc" -nologo -nostdlib -noconfig -target:library -optimize+ -unsafe -nowarn:1701,1702 @build/refs.rsp \
  -out:"$out/SiafuTranslation.dll" src/Plugin.cs
cp translation/*.txt "$out/"
cp fonts/* "$out/fonts/"
cp pictures/* "$out/pics/"
rm build/refs.rsp
echo "Готово: $out"
