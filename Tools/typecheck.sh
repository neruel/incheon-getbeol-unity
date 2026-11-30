#!/usr/bin/env bash
# Type-check the runtime scripts with the Roslyn compiler bundled in the Unity install (no Editor licence needed).
# Usage: bash Tools/typecheck.sh   (from the project root; needs Library/ScriptAssemblies from one earlier Unity run)
set -euo pipefail
E="${UNITY_DATA:-/c/Program Files/Unity/Hub/Editor/6000.6.11f1/Editor/Data}"
DOTNET="$E/NetCoreRuntime/dotnet.exe"
CSC="$(ls "$E"/DotNetSdk/sdk/*/Roslyn/bincore/csc.dll | head -1)"
NS="$(find "$E" -path '*ref/2.1.0/netstandard.dll' | head -1)"
OUT="$(mktemp -d)"
args=(-nologo -target:library -nostdlib -langversion:9 -nowarn:CS0618,CS0414,CS0649 "-out:$OUT/Getbeol.dll" "-r:$NS")
for f in "$E"/Managed/UnityEngine/*.dll; do args+=("-r:$f"); done
args+=("-r:Library/ScriptAssemblies/UnityEngine.UI.dll" "-r:Library/ScriptAssemblies/Unity.TextMeshPro.dll")
while IFS= read -r f; do args+=("$f"); done < <(find Assets/Scripts -name '*.cs')
"$DOTNET" "$CSC" "${args[@]}" && echo "TYPECHECK_OK"
rm -rf "$OUT"
