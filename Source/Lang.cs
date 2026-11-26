// Zen Fence - Desktop Icon Organizer & Fence Manager
// Developer: Serkan ŞENTÜRK
// Copyright © 2026 Serkan ŞENTÜRK. All Rights Reserved.

using System;
using System.IO;

namespace Zen
{
    public static class Lang
    {
        private static string _current = null;

        public static event Action LanguageChanged;

        private static string LangFilePath
        {
            get
            {
                string appData = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
                return Path.Combine(Path.Combine(appData, "ZenFence"), "lang.txt");
            }
        }

        public static string Current
        {
            get
            {
                if (_current == null)
                {
                    _current = LoadLanguage();
                }
                return _current;
            }
        }

        public static bool IsEnglish
        {
            get { return string.Equals(Current, "en", StringComparison.OrdinalIgnoreCase); }
        }

        public static string T(string en, string tr)
        {
            return IsEnglish ? en : tr;
        }

        public static void SetLanguage(string langCode)
        {
            string normalized = (langCode != null && langCode.Trim().ToLowerInvariant() == "tr") ? "tr" : "en";
            if (_current == normalized)
            {
                SaveLanguage(normalized);
                return;
            }

            _current = normalized;
            SaveLanguage(normalized);

            Action handler = LanguageChanged;
            if (handler != null)
            {
                handler();
            }
        }

        public static void Toggle()
        {
            SetLanguage(IsEnglish ? "tr" : "en");
        }

        private static string LoadLanguage()
        {
            try
            {
                string path = LangFilePath;
                if (File.Exists(path))
                {
                    string raw = File.ReadAllText(path).Trim().ToLowerInvariant();
                    if (raw == "tr" || raw == "en")
                    {
                        return raw;
                    }
                }
            }
            catch
            {
            }
            return "en";
        }

        private static void SaveLanguage(string langCode)
        {
            try
            {
                string path = LangFilePath;
                string dir = Path.GetDirectoryName(path);
                if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
                {
                    Directory.CreateDirectory(dir);
                }
                File.WriteAllText(path, langCode);
            }
            catch
            {
            }
        }
    }
}
