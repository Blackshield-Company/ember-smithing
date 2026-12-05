#!/usr/bin/env bash
# Build Ember Smithing: compile the Papyrus scripts, generate the plugin, package the FOMOD.
# The items and recipes are records; one script (EMB_TemperCarryAlias) keeps an item's improvement
# when a forge recipe turns it into the next tier. It uses SKSE functions, so it compiles against the
# modkit stubs plus the SKSE declarations in src/papyrus-skse-stubs/.
#
#   ./build.sh                     # everything, archive goes to ./dist
#   DIST_DIR=/some/dir ./build.sh
#   ./build.sh -H "<dir>"          # type-check against other headers (e.g. the game's sources + SKSE's)
#
# Needs: bash, curl, python3, .NET SDK 9, xmllint (optional, for FOMOD schema validation).
set -euo pipefail
cd "$(dirname "${BASH_SOURCE[0]}")"

NAME="EmberSmithing"
VERSION="$(sed -n 's/^## \[\([0-9][0-9.]*\)\].*/\1/p' CHANGELOG.md | head -1)"
DIST_DIR="${DIST_DIR:-dist}"
KIT="tools/modkit"
BUILD="build"
STAGE="$BUILD/stage"
export SOURCE_DATE_EPOCH="${SOURCE_DATE_EPOCH:-$(git log -1 --format=%ct 2>/dev/null || echo 315532800)}"

PAPYRUS_ARGS=()
while [[ $# -gt 0 ]]; do
  case "$1" in
    -H) PAPYRUS_ARGS+=(-H "$2"); shift 2 ;;
    *) echo "unknown argument: $1" >&2; exit 2 ;;
  esac
done

echo "== $NAME $VERSION"
rm -rf "$STAGE" "$BUILD/papyrus-headers"
mkdir -p "$STAGE/00 Core/Scripts" "$STAGE/10 Papyrus Sources/Source/Scripts" "$BUILD/papyrus-headers" "$DIST_DIR"

echo "== Papyrus"
if [[ ${#PAPYRUS_ARGS[@]} -eq 0 ]]; then
  # Modkit stubs + this mod's SKSE declarations: a stub that already exists gets the SKSE lines appended
  # (everything after its Scriptname line), a new one is copied.
  cp "$KIT/papyrus-stubs/"*.psc "$BUILD/papyrus-headers/"
  for f in src/papyrus-skse-stubs/*.psc; do
    dst="$BUILD/papyrus-headers/$(basename "$f")"
    if [[ -f "$dst" ]]; then tail -n +2 "$f" >> "$dst"; else cp "$f" "$dst"; fi
  done
  PAPYRUS_ARGS=(-H "$BUILD/papyrus-headers")
fi
"$KIT/papyrus/build-papyrus.sh" -i src/papyrus -o "$STAGE/00 Core/Scripts" "${PAPYRUS_ARGS[@]}"
cp src/papyrus/*.psc "$STAGE/10 Papyrus Sources/Source/Scripts/"

echo "== Plugin"
dotnet run --project src/plugin/EmberSmithing.Generator -c Release -- \
  --out "$BUILD/plugin" --ids src/plugin/formids.json --data src/plugin/vanilla-items.json --papyrus src/papyrus
python3 "$KIT/esp_check.py" "$BUILD/plugin/$NAME.esp"
cp "$BUILD/plugin/$NAME.esp" "$STAGE/00 Core/"

# Lowercase the Data folders the game opens by lowercase name: scripts, seq, sound/voice
# (and the rest of sound/). On Linux (Proton) the lookup prefers an exact-case folder, so a
# mod manager that deploys our "Scripts" next to another mod's "scripts" leaves ours unread.
for opt in "$STAGE"/*/; do
  if [[ -d "${opt}Scripts" ]]; then mv "${opt}Scripts" "${opt}scripts"; fi
  if [[ -d "${opt}SEQ" ]]; then mv "${opt}SEQ" "${opt}seq"; fi
  if [[ -d "${opt}Sound" ]]; then mv "${opt}Sound" "${opt}sound"; fi
  if [[ -d "${opt}sound/Voice" ]]; then mv "${opt}sound/Voice" "${opt}sound/voice"; fi
done

echo "== FOMOD"
ARCHIVE="$DIST_DIR/$NAME-$VERSION.zip"
python3 "$KIT/fomod/pack.py" --fomod fomod --stage "$STAGE" --version "$VERSION" --out "$ARCHIVE"
(cd "$DIST_DIR" && sha256sum "$(basename "$ARCHIVE")" > "$(basename "$ARCHIVE").sha256")
echo "== Done: $ARCHIVE"
