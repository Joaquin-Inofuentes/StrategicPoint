#!/bin/sh
# .meta a mano para todo Mil/** y Resources/Mil/** (guid = md5 de "SP.Mil:<ruta>"). Uso: desde la raiz del repo.
find Assets/_Project/Scripts/Mil Assets/_Project/Resources/Mil \( -name '*~' -prune \) -o -print | while read -r p; do
  case "$p" in *.meta) continue;; esac
  [ -e "$p.meta" ] && continue
  g=$(printf 'SP.Mil:%s' "$p" | md5sum | cut -c1-32)
  if [ -d "$p" ]; then printf 'fileFormatVersion: 2\nguid: %s\nfolderAsset: yes\n' "$g" > "$p.meta"; else printf 'fileFormatVersion: 2\nguid: %s\n' "$g" > "$p.meta"; fi
done
