#!/system/bin/sh
set -eu
BIN="${1:-./xquery-cli}"
echo "Device: $(getprop ro.product.model)"
echo "ABI: $(getprop ro.product.cpu.abi)"
echo "Page size: $(getconf PAGESIZE 2>/dev/null || echo unknown)"
"$BIN" --version
[ "$("$BIN" -qs:'1 + 2')" = "3" ]
[ "$("$BIN" -qs:'map { "a" : [10, 20] }?a?2')" = "20" ]
echo "Android XQuery smoke tests passed."
