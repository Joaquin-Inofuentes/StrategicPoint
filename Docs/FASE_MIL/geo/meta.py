#!/usr/bin/env python3
"""Escribe los .meta que falten bajo Mil/ con guid = md5('SP.Mil:<ruta desde la raiz>')."""
import hashlib, os
os.chdir(os.path.join(os.path.dirname(os.path.abspath(__file__)), "..", "..", ".."))
def meta(p):
    m = p + ".meta"
    if os.path.exists(m): return
    g = hashlib.md5(("SP.Mil:" + p).encode()).hexdigest()
    t = "fileFormatVersion: 2\nguid: %s\n" % g
    if os.path.isdir(p):
        t += "folderAsset: yes\nDefaultImporter:\n  externalObjects: {}\n  userData: \n  assetBundleName: \n  assetBundleVariant: \n"
    elif p.endswith(".cs"):
        t += "MonoImporter:\n  externalObjects: {}\n  serializedVersion: 2\n  defaultReferences: []\n  executionOrder: 0\n  icon: {instanceID: 0}\n  userData: \n  assetBundleName: \n  assetBundleVariant: \n"
    elif p.endswith(".txt"):
        t += "TextScriptImporter:\n  externalObjects: {}\n  userData: \n  assetBundleName: \n  assetBundleVariant: \n"
    else:
        t += "DefaultImporter:\n  externalObjects: {}\n  userData: \n  assetBundleName: \n  assetBundleVariant: \n"
    open(m, "w").write(t)
for base in ("Assets/_Project/Scripts/Mil", "Assets/_Project/Resources/Mil"):
    meta(base)
    for d, ds, fs in os.walk(base):
        for x in ds + [f for f in fs if not f.endswith(".meta")]:
            meta(os.path.join(d, x))
