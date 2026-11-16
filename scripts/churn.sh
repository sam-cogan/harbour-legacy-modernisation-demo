#!/usr/bin/env bash
# Changes per file over the last 12 months, most changed first.
git log --since="12 months ago" --name-only --pretty=format: -- src | grep -v '^$' | sort | uniq -c | sort -rn
