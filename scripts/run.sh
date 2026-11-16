#!/usr/bin/env bash
# Runs the web application on http://localhost:5080 (SQLite database created in src/Harbour.Web).
set -euo pipefail
cd "$(dirname "$0")/../src/Harbour.Web"
dotnet run --urls http://localhost:5080
