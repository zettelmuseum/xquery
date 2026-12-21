#!/bin/sh
set -eu

BIN="${1:-./out/xquery-cli}"
ROOT="$(CDPATH= cd -- "$(dirname -- "$0")/.." && pwd)"

[ "$("$BIN" -qs:'1 + 2')" = "3" ]
[ "$("$BIN" -qs:'map { "a" : [10, 20] }?a?2')" = "20" ]

RESULT="$("$BIN" -q:"$ROOT/tests/query.xq" -s:"$ROOT/tests/catalog.xml")"
printf '%s\n' "$RESULT" | grep -q Alpha
printf '%s\n' "$RESULT" | grep -q Beta

echo "All XQuery smoke tests passed."
