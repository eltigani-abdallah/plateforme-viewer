using System;
using System.Collections.Generic;
using UnityEngine;
using PlateformeViewer.Data;

namespace PlateformeViewer.Config
{
    [CreateAssetMenu(menuName = "Plateforme Viewer/Status Style")]
    public class StatusStyle : ScriptableObject
    {
        [Serializable] public struct Entry { public string statusId; public string label; public Color color; }

        public List<Entry> entries = new()
        {
            new Entry { statusId = StatusIds.Free, label = "Libre", color = new Color(0.30f, 0.69f, 0.31f) },
            new Entry { statusId = StatusIds.Occupied, label = "Occupée", color = new Color(0.90f, 0.22f, 0.21f) },
            new Entry { statusId = StatusIds.Unknown, label = "Inconnu", color = new Color(0.62f, 0.62f, 0.62f) },
        };

        public Entry Get(string id)
        {
            foreach (var e in entries) if (e.statusId == id) return e;
            foreach (var e in entries) if (e.statusId == StatusIds.Unknown) return e;
            return new Entry { statusId = id, label = id, color = Color.gray };
        }
    }
}
