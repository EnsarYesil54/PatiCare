#!/bin/bash
set -eu
cd "$(dirname "$0")"
# Ödevde tanımlanan yerel demo hesabı. Kalıcı sırları Git'e eklemeyin.
export DOTNET_HOSTBUILDER__RELOADCONFIGONCHANGE=false
export SeedAdmin__Password="${SeedAdmin__Password:-sau}"
exec dotnet run --no-launch-profile --urls "${PATICARE_URL:-http://localhost:5082}"
