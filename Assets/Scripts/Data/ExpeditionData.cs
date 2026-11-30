using System;
using System.Collections.Generic;
using UnityEngine;

namespace Getbeol
{
    [Serializable] public class Species
    {
        public string id, name, sci, category, stage, description, habitat, food, feature, hint, status, motion, url;
        public string[] sources;
    }
    /// <summary>Hiding spot in painting percentages; (ax, ay) is the alternate spot used on some replays.</summary>
    [Serializable] public class Spot { public string id; public float x, y, size, rotate, alpha, ax, ay; public bool HasAlt => ax > 0 && ay > 0; }
    [Serializable] public class Place { public string title, address, tip, observation, mapQuery, visitUrl; }
    [Serializable] public class Coast { public string id, name, subtitle; public int timeLimit; public Spot[] creatures; public Place place; }
    [Serializable] public class Catalog { public Species[] creatures; public Coast[] stages; }
    [Serializable] public class Record { public string id; public int stars, seconds; }
    [Serializable] public class Journal
    {
        const string Key = "getbeol.explorer.progress.v2";
        public int version = 2;
        public List<string> found = new List<string>();
        public List<string> seen = new List<string>();
        public List<Record> records = new List<Record>();
        public bool music = true, sound = true, still, introduced;
        public static Journal Read()
        {
            try {
                var data = JsonUtility.FromJson<Journal>(PlayerPrefs.GetString(Key, "{}"));
                if (data != null && data.version == 2 && data.found != null && data.records != null)
                {
                    if (data.seen == null) data.seen = new List<string>();
                    return data;
                }
            } catch (Exception e) { Debug.LogWarning(e.Message); }
            return new Journal();
        }
        public void Save() { PlayerPrefs.SetString(Key, JsonUtility.ToJson(this)); PlayerPrefs.Save(); }
        public bool Collect(string id)
        {
            if (found.Contains(id)) return false;
            found.Add(id); Save(); return true;
        }
        public bool MarkSeen(string id)
        {
            if (seen.Contains(id)) return false;
            seen.Add(id);
            return true;
        }
        public Record Best(string id) => records.Find(r => r.id == id);
        public void Finish(string id, int stars, int seconds)
        {
            var r = Best(id);
            if (r == null) records.Add(new Record { id = id, stars = stars, seconds = seconds });
            else { r.stars = Math.Max(r.stars, stars); r.seconds = Math.Min(r.seconds, seconds); }
            Save();
        }
    }
}
