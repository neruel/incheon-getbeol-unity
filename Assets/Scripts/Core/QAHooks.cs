using System;
using System.Linq;
using UnityEngine;

namespace Getbeol
{
    /// <summary>
    /// Developer/QA bridge, separate from the player-facing UI. Inactive unless the page URL contains "qa=1"
    /// (or running in the Editor). Browser tests call: unityInstance.SendMessage("Game", "QA", "field:0").
    /// </summary>
    public sealed class QAHooks : MonoBehaviour
    {
        bool enabledForSession;
        void Start()
        {
            enabledForSession = Application.isEditor || (Application.absoluteURL ?? "").Contains("qa=1");
            if (enabledForSession) { GameRoot.Transitions = false; Debug.Log("GETBEOL_QA_READY"); }
        }

        public void QA(string command)
        {
            if (!enabledForSession) return;
            var G = GameRoot.I;
            var parts = command.Split(':');
            int arg = parts.Length > 1 && int.TryParse(parts[1], out var n) ? n : 0;
            try
            {
                switch (parts[0])
                {
                    case "reset": G.Journal = new Journal(); G.Journal.introduced = true; G.SaveJournal(); G.Show(new TitleScreen()); break;
                    case "intro": G.Journal.introduced = false; G.SaveJournal(); break;
                    case "title": G.Show(new TitleScreen()); break;
                    case "map": G.Show(new MapScreen()); break;
                    case "brief": G.Show(new MapScreen()); (G.Current as MapScreen)?.QABrief(arg); break;
                    case "field": G.Show(new FieldScreen(arg)); break;
                    case "find": (G.Current as FieldScreen)?.QADiscover(arg); break;
                    case "where":   // logs a creature's screen position so tests can click it for real
                        var pt = (G.Current as FieldScreen).QAScreenPoint(arg);
                        Debug.Log("GETBEOL_WHERE " + Mathf.RoundToInt(pt.x) + " " + Mathf.RoundToInt(pt.y) + " " + Screen.height); break;
                    case "focus": (G.Current as FieldScreen)?.QAFocus(arg); break;
                    case "fieldstate": Debug.Log("GETBEOL_FIELD " + ((G.Current as FieldScreen)?.QAState() ?? "none")); break;
                    case "hint": (G.Current as FieldScreen)?.QAHint(); break;
                    case "zoom": (G.Current as FieldScreen)?.QAZoom(arg / 10f); break;
                    case "time": (G.Current as FieldScreen)?.QASkip(arg); break;
                    case "close": G.CloseModal(); break;
                    case "press":   // presses the visible button with this label, like a player would
                        var b = FindObjectsByType<UnityEngine.UI.Button>(FindObjectsInactive.Exclude).LastOrDefault(x => x.name == parts[1] && x.interactable);
                        if (b == null) throw new Exception("no button " + parts[1]);
                        b.onClick.Invoke(); break;
                    case "journal": G.Show(new JournalScreen(arg, null)); break;
                    case "collect":
                        foreach (var c in G.Catalog.stages.Take(arg <= 0 ? 3 : arg).SelectMany(s => s.creatures)) if (!G.Journal.found.Contains(c.id)) G.Journal.found.Add(c.id);
                        G.SaveJournal(); break;
                    case "audit": Debug.Log("GETBEOL_AUDIT overflow=[" + JournalBook.AuditOverflow(G.Canvas) + "]"); break;
                    case "variant": FieldScreen.ForceVariant = arg; break;   // -1 normal, 0 usual spots, 1 alternates
                    case "reveal": (G.Current as FieldScreen)?.QAReveal(); break;
                    case "transitions": GameRoot.Transitions = arg == 1; break;   // re-enable the tide wipe for recordings
                    case "compact": UIKit.Compact = arg == 1; G.Show(new TitleScreen()); break;
                    case "note": ScienceNotes.Show(arg); break;
                    case "result": G.Show(new ResultScreen(arg, 3, 142, 1, true)); break;
                    case "tide": G.Show(new TideScreen()); break;
                    case "settings": Dialogs.Settings(); break;
                    case "about": Dialogs.About(); break;
                    case "visit": Dialogs.Visit(arg); break;
                    case "rewards": Dialogs.Rewards(); break;
                    case "card": Souvenir.Export(Souvenir.Kind.Card, G.Catalog.creatures[arg], G.RegionIndex(G.Catalog.creatures[arg].stage)); break;
                    case "badge": Souvenir.Export(Souvenir.Kind.Badge, null, arg); break;
                    case "wallpaper": Souvenir.Export(Souvenir.Kind.Wallpaper, null, 0); break;
                    case "postcard": Souvenir.Export(Souvenir.Kind.Postcard, null, arg); break;
                    case "postcardview": Dialogs.Postcard(arg); break;
                    case "postcards": Dialogs.Postcards(); break;
                    case "clear":   // first clear of a region: record it, then show the result with the postcard arriving
                        G.Journal.Finish(G.Catalog.stages[arg].id, 3, 142); G.SaveJournal();
                        G.Show(new ResultScreen(arg, 3, 142, 1, true, 0, false, true)); break;
                    case "certificate": Souvenir.Export(Souvenir.Kind.Certificate, null, 0); break;
                    case "still": G.Journal.still = arg == 1; G.SaveJournal(); break;
                }
                Debug.Log("GETBEOL_QA_OK " + command);
            }
            catch (Exception e) { Debug.LogError("GETBEOL_QA_FAIL " + command + " " + e); }
        }
    }
}
