using System;
using System.IO;
using System.Linq;
using Getbeol;
using TMPro;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.TextCore.LowLevel;

/// <summary>
/// One-click project setup and builds (menu "Getbeol", or -executeMethod in batch mode):
///   CoastBuild.ImportTmp  → TMP essential resources (first run only)
///   CoastBuild.Prepare    → font atlases, text presets, scene, prefab, player and web settings
///   CoastBuild.Web        → Build/Web (Unity Web, gzip + decompression fallback for static hosting)
/// </summary>
public static class CoastBuild
{
    const string ScenePath = "Assets/Scenes/Game.unity";
    const string TypeDir = "Assets/Resources/Type";

    [MenuItem("Getbeol/1. Import TMP essentials")]
    public static void ImportTmp()
    {
        if (AssetDatabase.FindAssets("t:TMP_Settings").Length > 0) { Debug.Log("GETBEOL_TMP_PRESENT"); return; }
        var info = UnityEditor.PackageManager.PackageInfo.FindForAssetPath("Packages/com.unity.ugui/package.json");
        string pkg = Path.Combine(info.resolvedPath, "Package Resources", "TMP Essential Resources.unitypackage");
        AssetDatabase.ImportPackage(pkg, false);
        AssetDatabase.Refresh();
        Debug.Log("GETBEOL_TMP_IMPORTED " + pkg);
    }

    [MenuItem("Getbeol/2. Prepare project")]
    public static void Prepare()
    {
        Directory.CreateDirectory(TypeDir);
        AssetDatabase.Refresh();
        string corpus = string.Concat(Directory.GetFiles("Assets/Scripts", "*.cs", SearchOption.AllDirectories).Select(File.ReadAllText))
            + File.ReadAllText("Assets/Resources/Data/catalog.json")
            + "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789 .,:;!?'\"()[]{}<>/\\|-_+=*&%#@~·…★☆✓—–「」『』~";
        string glyphs = new string(corpus.Where(c => !char.IsControl(c) && !char.IsSurrogate(c)).Distinct().OrderBy(c => c).ToArray());
        var body = MakeFont("Body", "Pretendard-Bold", glyphs, 40, 5, null);
        var display = MakeFont("Display", "Jua-Regular", glyphs, 44, 6, body);

        Preset(display, "Display Outline", m =>
        {
            m.EnableKeyword("OUTLINE_ON"); m.SetFloat("_OutlineWidth", .24f); m.SetColor("_OutlineColor", Theme.Hex("#1F3A45"));
            m.SetFloat("_FaceDilate", .24f);
            m.EnableKeyword("UNDERLAY_ON"); m.SetColor("_UnderlayColor", new Color(0, 0, 0, .45f)); m.SetFloat("_UnderlayOffsetY", -.9f); m.SetFloat("_UnderlaySoftness", .25f);
        });
        Preset(display, "Display Shadow", m =>
        {
            m.EnableKeyword("UNDERLAY_ON"); m.SetColor("_UnderlayColor", new Color(.12f, .1f, .08f, .55f)); m.SetFloat("_UnderlayOffsetY", -.8f); m.SetFloat("_UnderlaySoftness", .15f);
        });
        Preset(body, "Body Shadow", m =>
        {
            m.EnableKeyword("UNDERLAY_ON"); m.SetColor("_UnderlayColor", new Color(0, 0, 0, .7f)); m.SetFloat("_UnderlayOffsetY", -.6f); m.SetFloat("_UnderlaySoftness", .6f);
            m.SetFloat("_UnderlayDilate", .3f);
        });

        // our fonts replace TMP's bundled Liberation Sans (removed to keep the web download small)
        var settings = Resources.Load<TMP_Settings>("TMP Settings");
        if (settings)
        {
            var so = new SerializedObject(settings);
            so.FindProperty("m_defaultFontAsset").objectReferenceValue = body;
            var fallbacks = so.FindProperty("m_fallbackFontAssets"); if (fallbacks != null) fallbacks.ClearArray();
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        // scene: camera + game root prefab
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        var camera = new GameObject("Camera", typeof(Camera), typeof(AudioListener)).GetComponent<Camera>();
        camera.tag = "MainCamera"; camera.orthographic = true; camera.clearFlags = CameraClearFlags.SolidColor;
        camera.backgroundColor = Theme.Hex("#1F3B46"); camera.transform.position = Vector3.back * 10; camera.cullingMask = 0;
        Directory.CreateDirectory("Assets/Prefabs");
        AssetDatabase.DeleteAsset("Assets/Prefabs/Expedition.prefab");
        AssetDatabase.DeleteAsset("Assets/Scenes/Coast.unity");
        var root = new GameObject("Game", typeof(GameRoot), typeof(QAHooks));
        var prefab = PrefabUtility.SaveAsPrefabAsset(root, "Assets/Prefabs/Game.prefab");
        UnityEngine.Object.DestroyImmediate(root); PrefabUtility.InstantiatePrefab(prefab);
        EditorSceneManager.SaveScene(scene, ScenePath);
        EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };

        // player + web settings
        PlayerSettings.companyName = "nerueldev"; PlayerSettings.productName = "인천 갯벌 탐험 2.0";
        PlayerSettings.bundleVersion = "2.1.0"; PlayerSettings.defaultScreenWidth = 1280; PlayerSettings.defaultScreenHeight = 720;
        PlayerSettings.runInBackground = false; PlayerSettings.colorSpace = ColorSpace.Gamma;
        PlayerSettings.SplashScreen.show = false; PlayerSettings.SplashScreen.showUnityLogo = false;
        PlayerSettings.WebGL.template = "PROJECT:FieldJournal";
        PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Gzip;
        PlayerSettings.WebGL.decompressionFallback = true;
        PlayerSettings.WebGL.dataCaching = true;
        PlayerSettings.WebGL.exceptionSupport = WebGLExceptionSupport.ExplicitlyThrownExceptionsOnly;
        PlayerSettings.WebGL.nameFilesAsHashes = false;
        PlayerSettings.SetManagedStrippingLevel(NamedBuildTarget.WebGL, ManagedStrippingLevel.Low);
        PlayerSettings.stripEngineCode = true;
        AssetDatabase.SaveAssets();
        Debug.Log("GETBEOL_PREPARED " + glyphs.Length + " glyphs");
    }

    static TMP_FontAsset MakeFont(string name, string source, string glyphs, int size, int padding, TMP_FontAsset fallback)
    {
        string file = TypeDir + "/" + name + ".asset";
        AssetDatabase.DeleteAsset(file);
        var font = AssetDatabase.LoadAssetAtPath<Font>("Assets/Fonts/" + source + ".ttf");
        var f = TMP_FontAsset.CreateFontAsset(font, size, padding, GlyphRenderMode.SDFAA, 2048, 1024, AtlasPopulationMode.Dynamic, true);
        f.name = name; AssetDatabase.CreateAsset(f, file);
        f.TryAddCharacters(glyphs, out string missing);
        foreach (var tex in f.atlasTextures) if (tex && !AssetDatabase.Contains(tex)) { tex.name = name + " Atlas"; AssetDatabase.AddObjectToAsset(tex, f); }
        if (!AssetDatabase.Contains(f.material)) { f.material.name = name + " Material"; AssetDatabase.AddObjectToAsset(f.material, f); }
        if (fallback) f.fallbackFontAssetTable = new System.Collections.Generic.List<TMP_FontAsset> { fallback };
        f.atlasPopulationMode = AtlasPopulationMode.Static;
        EditorUtility.SetDirty(f); AssetDatabase.SaveAssets();
        Debug.Log(name + ": " + f.atlasTextures.Length + " atlas page(s); unsupported glyphs: " + missing);
        return f;
    }

    static void Preset(TMP_FontAsset font, string name, Action<Material> setup)
    {
        string file = TypeDir + "/" + name + ".mat";
        AssetDatabase.DeleteAsset(file);
        var m = new Material(font.material) { name = name };
        setup(m);
        AssetDatabase.CreateAsset(m, file);
    }

    [MenuItem("Getbeol/3. Build Web")]
    public static void Web()
    {
        Prepare();   // always: regenerates the static font atlases so every string in code and data has its glyphs
        var report = BuildPipeline.BuildPlayer(new[] { ScenePath }, "Build/Web", BuildTarget.WebGL, BuildOptions.None);
        if (report.summary.result != BuildResult.Succeeded) throw new Exception("Web build failed: " + report.summary.result);
        Debug.Log("GETBEOL_WEB_OK " + report.summary.totalSize);
    }
}
