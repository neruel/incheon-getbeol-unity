using System;
using System.IO;
using System.Linq;
using Getbeol;
using TMPro;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.TextCore.LowLevel;

public static class CoastBuild
{
    const string ScenePath="Assets/Scenes/Coast.unity";
    [MenuItem("Getbeol/Prepare game assets")]
    public static void Prepare()
    {
        Directory.CreateDirectory("Assets/Resources/Type");
        AssetDatabase.Refresh();
        string corpus=string.Concat(Directory.GetFiles("Assets/Scripts","*.cs").Select(File.ReadAllText))
            +File.ReadAllText("Assets/Resources/Data/catalog.json")+"가나다라마바사아자차카타파하★−";
        string glyphs=new string(corpus.Where(c=>!char.IsControl(c)).Distinct().OrderBy(c=>c).ToArray());
        MakeFont("Body","NanumGothic-Bold",glyphs,48);
        MakeFont("Heading","NanumMyeongjo-ExtraBold",glyphs,68);
        var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
        var camera=new GameObject("Coast Camera",typeof(Camera),typeof(AudioListener)).GetComponent<Camera>();
        camera.tag="MainCamera";camera.orthographic=true;camera.clearFlags=CameraClearFlags.SolidColor;camera.backgroundColor=FieldUI.Ink;
        camera.transform.position=Vector3.back*10;
        Directory.CreateDirectory("Assets/Prefabs");
        var root=new GameObject("Expedition",typeof(Explorer));
        var prefab=PrefabUtility.SaveAsPrefabAsset(root,"Assets/Prefabs/Expedition.prefab");
        UnityEngine.Object.DestroyImmediate(root);PrefabUtility.InstantiatePrefab(prefab);
        EditorSceneManager.SaveScene(scene,ScenePath);
        EditorBuildSettings.scenes=new[]{new EditorBuildSettingsScene(ScenePath,true)};
        PlayerSettings.companyName="Coastal Field Journal";PlayerSettings.productName="Incheon Getbeol Explorer";
        PlayerSettings.bundleVersion="2.0.0";PlayerSettings.defaultScreenWidth=1280;PlayerSettings.defaultScreenHeight=720;
        PlayerSettings.WebGL.template="PROJECT:FieldJournal";
        PlayerSettings.WebGL.compressionFormat=WebGLCompressionFormat.Gzip;
        PlayerSettings.WebGL.decompressionFallback=true;
        PlayerSettings.runInBackground=false; PlayerSettings.colorSpace=ColorSpace.Gamma;
        AssetDatabase.SaveAssets();
        Debug.Log("GETBEOL_PREPARED "+glyphs.Length+" glyphs");
    }
    static void MakeFont(string name,string source,string glyphs,int size)
    {
        string file="Assets/Resources/Type/"+name+".asset";
        var f=AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(file);
        if(f==null)
        {
            f=TMP_FontAsset.CreateFontAsset(AssetDatabase.LoadAssetAtPath<Font>("Assets/Fonts/"+source+".ttf"),size,5,GlyphRenderMode.SDFAA,2048,2048,AtlasPopulationMode.Dynamic,true);
            f.name=name;AssetDatabase.CreateAsset(f,file);
        }
        f.atlasPopulationMode=AtlasPopulationMode.Dynamic;
        f.TryAddCharacters(glyphs,out string missing);
        foreach(var tex in f.atlasTextures) if(tex && !AssetDatabase.Contains(tex)){tex.name=name+" Atlas";AssetDatabase.AddObjectToAsset(tex,f);}
        if(!AssetDatabase.Contains(f.material)){f.material.name=name+" Material";AssetDatabase.AddObjectToAsset(f.material,f);}
        f.atlasPopulationMode=AtlasPopulationMode.Static;EditorUtility.SetDirty(f);
        Debug.Log(name+" unsupported glyphs: "+missing);
    }
    [MenuItem("Getbeol/Build Web")]
    public static void Web()
    {
        if(!File.Exists(ScenePath))Prepare();
        var report=BuildPipeline.BuildPlayer(new[]{ScenePath},"Build/Web",BuildTarget.WebGL,BuildOptions.None);
        if(report.summary.result!=BuildResult.Succeeded)throw new Exception("Web build failed: "+report.summary.result);
        Debug.Log("GETBEOL_WEB_OK "+report.summary.totalSize);
    }
}
