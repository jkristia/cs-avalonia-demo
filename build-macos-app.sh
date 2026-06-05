#!/usr/bin/env bash
# Packages Nimbus as a macOS .app bundle and launches it.
# On macOS a bare `dotnet run` binary is treated as a background process
# (no Dock icon, window may not come to the front). A .app bundle fixes that.
set -euo pipefail

cd "$(dirname "$0")"

APP="Nimbus.app"
ARCH="$(uname -m | sed 's/x86_64/x64/')"
RID="osx-${ARCH}"
PUBLISH_DIR="bin/macos-publish"

echo "Publishing (${RID})..."
rm -rf "${PUBLISH_DIR}" "${APP}"
dotnet publish -c Release -r "${RID}" --self-contained false \
    -p:UseAppHost=true -o "${PUBLISH_DIR}" >/dev/null

echo "Assembling ${APP} ..."
mkdir -p "${APP}/Contents/MacOS" "${APP}/Contents/Resources"
cp -R "${PUBLISH_DIR}"/* "${APP}/Contents/MacOS/"

cat > "${APP}/Contents/Info.plist" <<'PLIST'
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE plist PUBLIC "-//Apple//DTD PLIST 1.0//EN"
  "http://www.apple.com/DTDs/PropertyList-1.0.dtd">
<plist version="1.0">
<dict>
    <key>CFBundleName</key>            <string>Nimbus</string>
    <key>CFBundleDisplayName</key>     <string>Nimbus</string>
    <key>CFBundleIdentifier</key>      <string>com.nimbus.app</string>
    <key>CFBundleExecutable</key>      <string>Nimbus</string>
    <key>CFBundlePackageType</key>     <string>APPL</string>
    <key>CFBundleInfoDictionaryVersion</key><string>6.0</string>
    <key>CFBundleShortVersionString</key>   <string>1.0</string>
    <key>CFBundleVersion</key>         <string>1</string>
    <key>NSHighResolutionCapable</key> <true/>
    <key>LSMinimumSystemVersion</key>  <string>11.0</string>
</dict>
</plist>
PLIST

echo "Launching ${APP} ..."
open "${APP}"
echo "Done. Re-run this script after code changes, or use 'dotnet run' for quick iteration."
