using Getbeol;
using UnityEditor;
using UnityEngine;
using System.IO;

/// <summary>Developer tool: click on the painting to move a creature's hiding spot (Getbeol ▸ Species placement).</summary>
public sealed class SpotEditor : EditorWindow
{
    Catalog catalog; int region, slot; bool editAlt;
    const string DataPath = "Assets/Resources/Data/catalog.json";
    [MenuItem("Getbeol/Species placement")]
    static void ShowTool() => GetWindow<SpotEditor>("생물 배치");
    void OnEnable() { catalog = JsonUtility.FromJson<Catalog>(File.ReadAllText(DataPath)); }
    void OnGUI()
    {
        region = GUILayout.Toolbar(region, new[] { "송도", "강화", "영종·장봉" });
        var stage = catalog.stages[region];
        slot = EditorGUILayout.Popup("생물", slot, System.Array.ConvertAll(stage.creatures, c => System.Array.Find(catalog.creatures, d => d.id == c.id).name));
        editAlt = EditorGUILayout.Toggle("대체 위치(재탐험용) 편집", editAlt);
        EditorGUILayout.HelpBox("좌표는 그림 전체(1280×720 기준)의 백분율입니다. 하단 중앙의 단서 트레이(약 y 80% 이하, x 27~73%)는 피해서 배치하세요.", MessageType.Info);
        var rect = GUILayoutUtility.GetAspectRect(1280f / 720);
        GUI.DrawTexture(rect, Resources.Load<Texture2D>("Art/" + stage.id), ScaleMode.StretchToFill);
        EditorGUI.DrawRect(new Rect(rect.x + rect.width * .27f, rect.y + rect.height * .8f, rect.width * .46f, rect.height * .2f), new Color(1, .9f, .6f, .25f));
        for (int i = 0; i < stage.creatures.Length; i++)
        {
            var s = stage.creatures[i]; float size = Mathf.Max(51, s.size * 12.8f) * rect.width / 1280;
            float px = editAlt ? s.ax : s.x, py = editAlt ? s.ay : s.y;
            GUI.DrawTexture(new Rect(rect.x + rect.width * px / 100 - size / 2, rect.y + rect.height * py / 100 - size / 2, size, size),
                Resources.Load<Texture2D>("Creatures/" + s.id), ScaleMode.ScaleToFit, true);
        }
        var ev = Event.current;
        if (ev.type == EventType.MouseDown && rect.Contains(ev.mousePosition))
        {
            var pt = ev.mousePosition - rect.position;
            float nx = Mathf.Round(1000 * pt.x / rect.width) / 10, ny = Mathf.Round(1000 * pt.y / rect.height) / 10;
            if (editAlt) { stage.creatures[slot].ax = nx; stage.creatures[slot].ay = ny; } else { stage.creatures[slot].x = nx; stage.creatures[slot].y = ny; }
            ev.Use(); Repaint();
        }
        if (GUILayout.Button("배치 저장")) { File.WriteAllText(DataPath, JsonUtility.ToJson(catalog, true)); AssetDatabase.ImportAsset(DataPath); }
    }
}
