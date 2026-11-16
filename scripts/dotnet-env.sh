# Usage: source scripts/dotnet-env.sh
# Puts the side-by-side .NET install from setup-mac.sh first on PATH for this shell.
export DOTNET_ROOT="${DOTNET_INSTALL_DIR:-$HOME/.dotnet}"
export PATH="$DOTNET_ROOT:$DOTNET_ROOT/tools:$PATH"
export DOTNET_CLI_TELEMETRY_OPTOUT=1
dotnet --version
