using UnityEditor;
using UnityEngine;

/// <summary>Import rules for every game texture: sprites, 9-slice borders for the UI kit, web compression.</summary>
public sealed class CoastImport : AssetPostprocessor
{
    static readonly string[] Roots = { "Assets/Resources/Art/", "Assets/Resources/Creatures/", "Assets/Resources/Kit/", "Assets/Resources/Scene/", "Assets/Resources/Mascot/" };

    void OnPreprocessTexture()
    {
        bool ours = false;
        foreach (var r in Roots) ours |= assetPath.StartsWith(r);
        if (!ours) return;
        var t = (TextureImporter)assetImporter;
        t.textureType = TextureImporterType.Sprite; t.spriteImportMode = SpriteImportMode.Single;
        t.mipmapEnabled = false; t.alphaIsTransparency = true; t.npotScale = TextureImporterNPOTScale.None;
        t.wrapMode = TextureWrapMode.Clamp; t.filterMode = FilterMode.Bilinear;
        bool kit = assetPath.Contains("/Kit/");
        string name = System.IO.Path.GetFileNameWithoutExtension(assetPath);
        int max = 2048;
        t.maxTextureSize = max;
        t.textureCompression = TextureImporterCompression.Compressed;
        var web = t.GetPlatformTextureSettings("WebGL");
        web.name = "WebGL"; web.overridden = true; web.maxTextureSize = max;
        web.format = assetPath.EndsWith(".jpg") ? TextureImporterFormat.DXT1Crunched : TextureImporterFormat.DXT5Crunched;
        web.compressionQuality = kit ? 100 : 85;
        t.SetPlatformTextureSettings(web);
        if (kit) t.spriteBorder = Border(name);
    }

    void OnPreprocessAudio()
    {
        if (!assetPath.StartsWith("Assets/Resources/Audio/")) return;
        var a = (AudioImporter)assetImporter;
        bool loop = assetPath.EndsWith("bgm.wav") || assetPath.EndsWith("ambience.wav");
        a.forceToMono = true;
        var s = a.defaultSampleSettings;
        s.loadType = loop ? AudioClipLoadType.CompressedInMemory : AudioClipLoadType.DecompressOnLoad;
        s.compressionFormat = AudioCompressionFormat.Vorbis; s.quality = loop ? .45f : .7f;
        s.preloadAudioData = true;
        a.defaultSampleSettings = s;
    }

    // (left, bottom, right, top) in source pixels; kit sprites are drawn at 2x.
    static Vector4 Border(string name)
    {
        if (name == "paper") return new Vector4(80, 80, 80, 80);
        if (name == "card") return new Vector4(52, 52, 52, 52);
        if (name == "glass") return new Vector4(92, 92, 92, 92);
        if (name.StartsWith("btn_")) return new Vector4(100, 110, 100, 100);
        if (name.StartsWith("ribbon_")) return new Vector4(200, 0, 200, 0);
        if (name == "bar") return new Vector4(23, 23, 23, 23);
        return Vector4.zero;
    }
}
