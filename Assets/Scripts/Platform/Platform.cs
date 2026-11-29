using System.IO;
using System.Runtime.InteropServices;
using UnityEngine;

namespace Getbeol
{
    /// <summary>Browser and desktop integration: external links and image downloads.</summary>
    public static class Platform
    {
#if UNITY_WEBGL && !UNITY_EDITOR
        [DllImport("__Internal")] static extern void SaveFieldPrint(byte[] data, int length, string filename);
        [DllImport("__Internal")] static extern void OpenFieldLink(string url);
#endif
        public static string LastSavedPath { get; private set; }

        public static void OpenUrl(string url)
        {
            if (string.IsNullOrEmpty(url)) return;
#if UNITY_WEBGL && !UNITY_EDITOR
            OpenFieldLink(url);
#else
            Application.OpenURL(url);
#endif
        }

        /// <summary>Downloads a PNG in the browser; elsewhere writes it to persistentDataPath.</summary>
        public static void SavePng(byte[] bytes, string file)
        {
#if UNITY_WEBGL && !UNITY_EDITOR
            SaveFieldPrint(bytes, bytes.Length, file);
            LastSavedPath = file;
#else
            LastSavedPath = Path.Combine(Application.persistentDataPath, file);
            File.WriteAllBytes(LastSavedPath, bytes);
            Debug.Log("GETBEOL_SAVED " + LastSavedPath);
#endif
        }
    }
}
