#!/usr/bin/env bash
# Validates Mermaid diagrams by rendering them with the official Mermaid CLI.
# Usage: validate.sh <file.md|file.mmd> [more files...]
# Exit code 0 when every diagram renders, 1 otherwise.
set -uo pipefail

if [ "$#" -eq 0 ]; then
  echo "Usage: $0 <file.md|file.mmd> [...]" >&2
  exit 2
fi
if ! command -v npx >/dev/null 2>&1; then
  echo "npx not found. Install Node.js 18 or later, or check the rules in SKILL.md by hand." >&2
  exit 2
fi

MMDC="npx -y -p @mermaid-js/mermaid-cli@11 mmdc"
work=$(mktemp -d)
trap 'rm -rf "$work"' EXIT
fail=0
count=0

check() {
  local src="$1" label="$2"
  count=$((count + 1))
  if out=$($MMDC -q -i "$src" -o "$work/out.svg" 2>&1); then
    echo "OK    $label"
  else
    echo "FAIL  $label"
    echo "$out" | grep -E "Parse error|Expecting|Error:|^\.\.\.|\^" | head -4 | cut -c1-160 | sed "s/^/      /"
    fail=1
  fi
}

for f in "$@"; do
  if [ ! -f "$f" ]; then
    echo "FAIL  $f (file not found)"; fail=1; continue
  fi
  case "$f" in
    *.mmd) check "$f" "$f" ;;
    *.md)
      n=0
      awk -v dir="$work" '
        /^[ \t]*```mermaid[ \t]*$/ { inblock=1; n++; file=sprintf("%s/block%d.mmd", dir, n); start=NR+1; print start > (file ".line"); next }
        inblock && /^[ \t]*```[ \t]*$/ { inblock=0; close(file); next }
        inblock { print > file }
      ' "$f"
      for b in "$work"/block*.mmd; do
        [ -e "$b" ] || continue
        n=$((n + 1))
        line=$(cat "$b.line")
        check "$b" "$f block $n (starts line $line)"
        rm -f "$b" "$b.line"
      done
      [ "$n" -eq 0 ] && echo "NOTE  $f has no mermaid blocks"
      ;;
    *) echo "SKIP  $f (not .md or .mmd)" ;;
  esac
done

[ "$count" -gt 0 ] && [ "$fail" -eq 0 ] && echo "All $count diagram(s) valid."
exit $fail
