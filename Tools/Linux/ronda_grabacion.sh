#!/bin/bash
# Reanudable: salta los niveles ya grabados con esta build.
cd /home/user/StrategicPoint
B=/opt/spbuild2
if [ ! -f Logs/cola/ronda.build_ok ]; then
  XVFB=1 Tools/Linux/unity_cola.sh j7_final1 -quit -executeMethod SP.EditorTools.CliBuilder.BuildLinux64 -salida $B/StrategicPoint.x86_64 || { echo BUILD_FALLO; exit 1; }
  git checkout -q Assets/Settings/UniversalRenderPipelineGlobalSettings.asset ProjectSettings/ProjectSettings.asset ProjectSettings/UnityConnectSettings.asset
  touch Logs/cola/ronda.build_ok
fi
for p in ${TANDA:-bruma:800 dominio:800 n3:600 n4:660 n5:720 n1:900 n2:1200 tutorial:600}; do
  m=${p%:*}
  [ $B/out/$m.mp4 -nt Logs/cola/ronda.build_ok ] && { echo "YA $m"; continue; }
  timeout 3600 Tools/Linux/piloto.sh $m ${p#*:}; echo "TERMINADO $m rc=$? $(date -u +%T)"
done
echo FIN_RONDA
