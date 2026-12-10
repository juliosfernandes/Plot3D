#!/bin/bash
# Local compile check (Linux/macOS with Mono, no .NET SDK needed): core, OpenGL, WinForms and examples with mcs.
# Reference DLLs (OpenTK, GLControl) come from the CI log (lines starting with RD:, a base64 zip) into $REFDLLS.
# Plot3D.Skia, the demo and the tests are checked by the CI only.
R=${REFDLLS:-$HOME/refdlls}; O=${OUT:-/tmp/mcsout}; mkdir -p $O /tmp/mcs_tmp; cd "$(dirname "$0")/.."
SYS="-r:System.dll -r:System.Core.dll -r:System.Numerics.dll -r:System.Xml.dll -r:System.Xml.Linq.dll"
FLAGS="-langversion:experimental -nowarn:1591,0618,0169,0414,0649,0219,0168"
files() { find "$1" -name "*.cs" -not -path "*/obj*" -not -path "*/bin*"; }
# mcs can't parse `case X when cond:`; compile temporary copies with that label replaced (check only)
fix() { for f in $(files "$1"); do if grep -q "case .* when " "$f"; then t=/tmp/mcs_tmp/$(echo $f | tr '/' '_'); sed -E 's/case ([A-Za-z0-9_.]+) when [^:]+:/case (\1) + 1000:/' "$f" > $t; echo $t; else echo $f; fi; done; }
build() { name=$1; dir=$2; shift 2; fix $dir > /tmp/list_$name.txt; out=$(mcs -target:library $FLAGS $SYS "$@" -out:$O/$name.dll @/tmp/list_$name.txt 2>&1 | grep -E "error"); if [ -z "$out" ]; then echo "OK   $name"; else echo "FAIL $name"; echo "$out" | head -15; fi; }
build Plot3D src/Plot3D
build Plot3D.OpenGL src/Plot3D.OpenGL -r:$O/Plot3D.dll -resource:src/Plot3D.OpenGL/FontAtlas.bin,Plot3D.OpenGL.FontAtlas.bin
build Plot3D.WinForms src/Plot3D.WinForms -r:$O/Plot3D.dll -r:$O/Plot3D.OpenGL.dll -r:$R/OpenTK.dll -r:$R/OpenTK.GLControl.dll -r:System.Windows.Forms.dll -r:System.Drawing.dll
build Plot3D.Examples src/tests/Plot3D.Examples -r:$O/Plot3D.dll
