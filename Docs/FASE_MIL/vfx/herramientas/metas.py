#!/usr/bin/env python3
"""Escribe los .meta que faltan bajo Mil/ con guid determinista: md5('SP.Mil:<ruta desde la raiz>')."""
import hashlib, os, sys
os.chdir(os.path.join(os.path.dirname(os.path.abspath(__file__)), "..", "..", "..", ".."))
BASES = ["Assets/_Project/Scripts/Mil", "Assets/_Project/Resources/Mil", "Assets/_Project/Scenes/Mil"]
def meta(ruta, es_dir):
    g = hashlib.md5(f"SP.Mil:{ruta}".encode()).hexdigest()
    if os.path.exists(ruta + ".meta") and f"guid: {g}\n" in open(ruta + ".meta").read(): return 0
    ext = os.path.splitext(ruta)[1]
    if es_dir: cuerpo = "folderAsset: yes\nDefaultImporter:\n  externalObjects: {}\n  userData: \n  assetBundleName: \n  assetBundleVariant: \n"
    elif ext == ".cs": cuerpo = "MonoImporter:\n  externalObjects: {}\n  serializedVersion: 2\n  defaultReferences: []\n  executionOrder: 0\n  icon: {instanceID: 0}\n  userData: \n  assetBundleName: \n  assetBundleVariant: \n"
    elif ext == ".txt": cuerpo = "TextScriptImporter:\n  externalObjects: {}\n  userData: \n  assetBundleName: \n  assetBundleVariant: \n"
    else: cuerpo = "DefaultImporter:\n  externalObjects: {}\n  userData: \n  assetBundleName: \n  assetBundleVariant: \n"
    open(ruta + ".meta", "w").write(f"fileFormatVersion: 2\nguid: {g}\n{cuerpo}")
    return 1
n = 0
for base in BASES:
    if not os.path.isdir(base): continue
    d = base
    while "/Mil" in d:
        n += meta(d, True); d = os.path.dirname(d)
    for raiz, dirs, files in os.walk(base):
        for x in dirs: n += meta(os.path.join(raiz, x), True)
        for x in files:
            if not x.endswith(".meta"): n += meta(os.path.join(raiz, x), False)
print(f"{n} meta nuevos")
