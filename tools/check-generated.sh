#!/usr/bin/env sh
# Verifies every generated file against the pinned spec. Pass --write to regenerate them instead.
set -eu
cd "$(dirname "$0")/.."
mode=--check
if [ "${1:-}" = "--write" ]; then mode=; fi
for generator in generate-foundation-models generate-core generate-core-fixtures generate-endpoint-invoker generate-coverage generate-runtime-spec; do
  python3 "tools/$generator.py" $mode
done
if [ -z "$mode" ]; then python3 tools/check-readme.py --write; else python3 tools/check-readme.py; fi
