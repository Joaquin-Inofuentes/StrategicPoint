// VFXFinal · WP-14 · contrato v2-SP
using System;
using System.IO;
using System.Text;

namespace DaVinci.VFXFinal.Settings
{
    /// <summary>Archivo en disco: escribe a <c>.tmp</c> y reemplaza; el roto se aparta como <c>.bad</c>.</summary>
    public sealed class FileSettingsStorage : ISettingsStorage
    {
        private static readonly UTF8Encoding Utf8NoBom = new UTF8Encoding(false);
        private readonly string _path;

        public FileSettingsStorage(string path)
        {
            if (string.IsNullOrEmpty(path))
            {
                throw new ArgumentException("ruta vacía", nameof(path));
            }

            _path = path;
        }

        public string Path => _path;

        public StorageRead TryRead(out string text)
        {
            text = null;
            try
            {
                if (!File.Exists(_path))
                {
                    return StorageRead.Missing;
                }

                text = File.ReadAllText(_path, Encoding.UTF8);
                return StorageRead.Ok;
            }
            catch (Exception e) when (e is IOException || e is UnauthorizedAccessException || e is System.Security.SecurityException)
            {
                return StorageRead.Unreadable;
            }
        }

        public bool TryWrite(string text)
        {
            string tmp = _path + ".tmp";
            try
            {
                string dir = System.IO.Path.GetDirectoryName(_path);
                if (!string.IsNullOrEmpty(dir))
                {
                    Directory.CreateDirectory(dir);
                }

                File.WriteAllText(tmp, text, Utf8NoBom);
                if (File.Exists(_path))
                {
                    File.Replace(tmp, _path, null);
                }
                else
                {
                    File.Move(tmp, _path);
                }

                return true;
            }
            catch (Exception e) when (e is IOException || e is UnauthorizedAccessException || e is System.Security.SecurityException)
            {
                TryDelete(tmp);
                return false;
            }
        }

        public bool TryQuarantine()
        {
            try
            {
                if (!File.Exists(_path))
                {
                    return true;
                }

                string bad = _path + ".bad";
                if (File.Exists(bad))
                {
                    File.Delete(bad);
                }

                File.Move(_path, bad);
                return true;
            }
            catch (Exception e) when (e is IOException || e is UnauthorizedAccessException || e is System.Security.SecurityException)
            {
                return false;
            }
        }

        public bool TryBackup(string suffix)
        {
            try
            {
                if (!File.Exists(_path))
                {
                    return true;
                }

                File.Copy(_path, _path + suffix, true);
                return true;
            }
            catch (Exception e) when (e is IOException || e is UnauthorizedAccessException || e is System.Security.SecurityException)
            {
                return false;
            }
        }

        private static void TryDelete(string path)
        {
            try
            {
                if (File.Exists(path))
                {
                    File.Delete(path);
                }
            }
            catch (Exception e) when (e is IOException || e is UnauthorizedAccessException)
            {
                // sin importancia: queda un .tmp suelto que la próxima escritura pisa
            }
        }
    }
}
