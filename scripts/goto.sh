#!/usr/bin/env bash
# Puts the working folder into a demo state on the branch "stage".
#   scripts/goto.sh 0   baseline (.NET 8, nothing generated)        tag demo-start
#   scripts/goto.sh 1   after Demo 1 (skills already run)            branch prerun/demo1
#   scripts/goto.sh 2   after Demo 2 (seams ranked)                  branch prerun/demo2
#   scripts/goto.sh 3   after Demo 3 (upgraded to .NET 10)           tag solution-3
#   scripts/goto.sh 4   after Demo 4 (pricing behind a seam)         tag solution-4
#   scripts/goto.sh 5   after Demo 5 (refunds behind a seam)         tag solution-5
# Demo N starts at state N-1. If a live run overruns, jump to state N.
# WARNING: discards uncommitted changes and anything committed on "stage".
set -euo pipefail
cd "$(git rev-parse --show-toplevel)"

case "${1:-}" in
  0) ref=demo-start ;;
  1) ref=prerun/demo1 ;;
  2) ref=prerun/demo2 ;;
  3) ref=solution-3 ;;
  4) ref=solution-4 ;;
  5) ref=solution-5 ;;
  *) sed -n '2,9p' "$0" | sed 's/^# \{0,1\}//'; exit 2 ;;
esac

git reset --quiet --hard
git clean --quiet -fd
git switch --quiet -C stage "$ref"
for b in $(git branch --format='%(refname:short)' --list 'upgrade*'); do git branch --quiet -D "$b"; done
rm -f src/Harbour.Web/harbour.db*

echo "State $1: branch 'stage' at $ref ($(git log -1 --format='%h %s'))"
