using UnityEditor;
using UnityEngine;
public sealed class CoastImport : AssetPostprocessor
{
    void OnPreprocessTexture()
    {
        if(!assetPath.StartsWith("Assets/Resources/Art/") && !assetPath.StartsWith("Assets/Resources/UI/") && !assetPath.StartsWith("Assets/Resources/Creatures/"))return;
        var t=(TextureImporter)assetImporter;t.textureType=TextureImporterType.Sprite;t.spriteImportMode=SpriteImportMode.Single;
        t.mipmapEnabled=false;t.alphaIsTransparency=true;t.npotScale=TextureImporterNPOTScale.None;t.wrapMode=TextureWrapMode.Clamp;
        t.maxTextureSize=2048;t.textureCompression=TextureImporterCompression.Uncompressed;
        if(assetPath.EndsWith("/panel.png")) t.spriteBorder=new Vector4(17,17,17,17);
    }
}
