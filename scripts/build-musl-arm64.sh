#!/bin/sh
set -eu

cd /src

apk add --no-cache clang lld build-base cmake binutils file zlib-dev zlib-static icu-dev icu-static icu-data-full

ICU_DATA="$(find /usr/share/icu -type f -name 'icudt*.dat' | head -n 1)"
test -n "$ICU_DATA"

dotnet --info

dotnet publish src/XQueryCli.csproj \
  --configuration Release \
  --runtime linux-musl-arm64 \
  --self-contained true \
  --output out \
  -p:PublishAot=true \
  -p:StaticExecutable=true \
  -p:LinkerFlavor=lld \
  -p:StaticICULinking=true \
  -p:EmbedIcuDataPath="$ICU_DATA" \
  -p:StripSymbols=true

test -x out/xquery-cli
file out/xquery-cli
readelf -hW out/xquery-cli | grep -q AArch64

if readelf -lW out/xquery-cli | grep -q INTERP; then
  echo "ERROR: ELF interpreter present" >&2
  exit 1
fi

if readelf -dW out/xquery-cli 2>/dev/null | grep -q NEEDED; then
  echo "ERROR: shared-library dependency present" >&2
  exit 1
fi

timeout 60 sh -x tests/smoke.sh ./out/xquery-cli
./out/xquery-cli --version
(cd out && sha256sum xquery-cli > SHA256SUMS)
