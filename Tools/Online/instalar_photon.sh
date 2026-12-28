#!/usr/bin/env bash
# Instala Photon Fusion 2 en ESTA copia del proyecto. Nada de lo que escribe se versiona (.gitignore).
#   SP_PHOTON_APPID=<App ID> Tools/Online/instalar_photon.sh <carpeta que contiene Assets/Photon> [--wss443]
# La carpeta puede ser un clon de DV_C5_Juego (con git lfs pull -I "Assets/Photon/**") o un proyecto con el .unitypackage importado.
# --wss443: solo para redes que bloquean UDP (contenedores): Photon por WebSocket seguro en el puerto 443, con HTTPS_PROXY si existe.
set -euo pipefail
P="$(cd "$(dirname "$0")/../.." && pwd)"
O="${1:?falta la carpeta con Assets/Photon}"; [ -d "$O/Assets/Photon" ] && O="$O/Assets/Photon"
: "${SP_PHOTON_APPID:?falta SP_PHOTON_APPID (el App ID no se escribe en ningun archivo versionado)}"
[ "$(stat -c%s "$O/Fusion/Assemblies/Fusion.Runtime.dll")" -gt 10000 ] || { echo "Las DLL son punteros de LFS: corre git lfs pull en el origen"; exit 2; }
D="$P/Assets/Photon"; mkdir -p "$D"
cp -r "$O/Fusion" "$O/Fusion.meta" "$O/PhotonLibs" "$O/PhotonLibs.meta" "$D/"
R="$D/Fusion/Resources/PhotonAppSettings.asset"
sed -i -E "s/^( *AppIdFusion:).*/\1 $SP_PHOTON_APPID/; s/^( *AppId(Chat|Voice):).*/\1 /; s/^( *FixedRegion:).*/\1 ${SP_PHOTON_REGION:-sa}/" "$R"
# csc.rsp alcanza a Assembly-CSharp y no toca ProjectSettings: sin SDK el proyecto sigue compilando.
echo "-define:SP_FUSION" > "$P/Assets/csc.rsp"
if [ "${2:-}" = "--wss443" ]; then
  python3 - "$D/PhotonLibs/WebSocket" <<'PY'
import json, sys, os
d = sys.argv[1]
a = os.path.join(d, 'PhotonWebSocket.asmdef'); j = json.load(open(a)); j['includePlatforms'] = []; json.dump(j, open(a, 'w'), indent=4)
s = os.path.join(d, 'SocketWebTcp.cs'); t = open(s, encoding='utf-8-sig').read()
viejo = 'new WebSocket(new Uri(this.ConnectAddress)'
if 'Puerto443' not in t:
    assert viejo in t
    t = t.replace(viejo, 'new WebSocket(Puerto443(this.ConnectAddress)')
    t = t.replace('public override bool Connect()', 'static Uri Puerto443(string u) { var b = new UriBuilder(u); b.Port = 443; UnityEngine.Debug.Log("[Red] WSS " + b.Host + ":443 " + b.Path); return b.Uri; }\n\n        public override bool Connect()', 1)
    open(s, 'w', encoding='utf-8').write(t)
PY
fi
for f in Assets/Photon/Fusion Assets/csc.rsp "$R"; do git -C "$P" check-ignore -q "$f" || { echo "OJO: git no esta ignorando $f"; exit 3; }; done
echo "Photon $(head -1 "$D/Fusion/build_info.txt") instalado en $D (region ${SP_PHOTON_REGION:-sa})"
