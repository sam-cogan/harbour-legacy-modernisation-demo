#!/usr/bin/env bash
# Installs the .NET 10 SDK and the .NET 8 runtime side by side in ~/.dotnet (no admin rights needed).
# The .NET 8 runtime is needed to run the application and tests before the upgrade.
set -euo pipefail
DIR="${DOTNET_INSTALL_DIR:-$HOME/.dotnet}"
curl -sSL https://dot.net/v1/dotnet-install.sh -o /tmp/dotnet-install.sh
bash /tmp/dotnet-install.sh --channel 10.0 --install-dir "$DIR"
bash /tmp/dotnet-install.sh --channel 8.0 --runtime aspnetcore --install-dir "$DIR"
echo
echo "Installed to $DIR. In each terminal used for the demo run:"
echo "  source scripts/dotnet-env.sh"
"$DIR/dotnet" --list-sdks
"$DIR/dotnet" --list-runtimes
