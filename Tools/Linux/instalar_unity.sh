#!/usr/bin/env bash
# Instala Unity 6000.6.2f1 en /opt/unity y activa la licencia con $Unity_Gmail / $Unity_Pass (no se imprimen).
set -euo pipefail
B=https://download.unity3d.com/download_unity/770e33f6875c/LinuxEditorInstaller
apt-get update -qq && apt-get install -y -qq libgtk-3-0 libnss3 libasound2t64 libgbm1 libglu1-mesa libgl1-mesa-dri mesa-vulkan-drivers xvfb libxtst6 libxss1 libsecret-1-0 ffmpeg pulseaudio pulseaudio-utils >/dev/null
if [ ! -x /opt/unity/Editor/Unity ]; then
  mkdir -p /opt/unitydl /opt/unity && cd /opt/unitydl
  curl -sS --retry 4 -o Unity.tar.xz "$B/Unity.tar.xz"
  echo "fda91bf4779b8a19bdfa29f516378416  Unity.tar.xz" | md5sum -c
  tar -xJf Unity.tar.xz -C /opt/unity && rm Unity.tar.xz
fi
c=/opt/unity/Editor/Data/Resources/Licensing/Client/Unity.Licensing.Client
"$c" --activate-all --include-personal --username "$Unity_Gmail" --password "$Unity_Pass" 2>&1 | sed "s/${Unity_Gmail}/<mail>/g" | tail -8
"$c" --showEntitlements 2>&1 | sed "s/${Unity_Gmail}/<mail>/g" | head -12
