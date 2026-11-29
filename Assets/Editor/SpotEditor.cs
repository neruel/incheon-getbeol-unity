using Getbeol;
using UnityEditor;
using UnityEngine;
using System.IO;

public sealed class SpotEditor : EditorWindow
{
    Catalog catalog;int region,slot;
    const string DataPath="Assets/Resources/Data/catalog.json";
    [MenuItem("Getbeol/Species placement")]
    static void ShowTool() => GetWindow<SpotEditor>("생물 배치");
    void OnEnable(){catalog=JsonUtility.FromJson<Catalog>(File.ReadAllText(DataPath));}
    void OnGUI()
    {
        region=GUILayout.Toolbar(region,new[]{"송도","강화","영종·장봉"});
        var stage=catalog.stages[region];
        slot=EditorGUILayout.Popup("생물",slot,System.Array.ConvertAll(stage.creatures,c=>System.Array.Find(catalog.creatures,d=>d.id==c.id).name));
        var rect=GUILayoutUtility.GetAspectRect(1280f/525);
        GUI.DrawTexture(rect,Resources.Load<Texture2D>("Art/"+stage.id),ScaleMode.StretchToFill);
        for(int i=0;i<stage.creatures.Length;i++)
        {
            var s=stage.creatures[i];float size=rect.width*s.size/100;
            GUI.DrawTexture(new Rect(rect.x+rect.width*s.x/100-size/2,rect.y+rect.height*s.y/100-size/2,size,size),Resources.Load<Texture2D>("Creatures/"+s.id),ScaleMode.ScaleToFit,true);
        }
        var ev=Event.current;
        if(ev.type==EventType.MouseDown&&rect.Contains(ev.mousePosition)){var pt=ev.mousePosition-rect.position;stage.creatures[slot].x=100*pt.x/rect.width;stage.creatures[slot].y=100*pt.y/rect.height;ev.Use();Repaint();}
        if(GUILayout.Button("선택한 배치 저장")){File.WriteAllText(DataPath,JsonUtility.ToJson(catalog,true));AssetDatabase.ImportAsset(DataPath);}
    }
}
