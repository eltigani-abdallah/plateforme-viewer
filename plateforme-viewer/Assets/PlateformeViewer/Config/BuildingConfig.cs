using System;
using System.Collections.Generic;
using UnityEngine;

namespace PlateformeViewer.Config
{
    [Serializable]
    public class RoomDefinition
    {
        public string code;          // code envoyé à l'API (ex: "AMPHI-A")
        public string displayName;   // nom de secours si l'API ne répond pas
        public string sceneObjectName; // nom de l'objet dans le modèle (ex: "VERT_1")
    }

    [Serializable]
    public class ApiEndpoint
    {
        public string name;     // ex: "Groupe logiciel 1"
        public string baseUrl;  // ex: https://domaine/api/v1
    }

    /// <summary>Tout ce qui change d'un bâtiment / d'un jeu de données à l'autre.</summary>
    [CreateAssetMenu(menuName = "Plateforme Viewer/Building Config")]
    public class BuildingConfig : ScriptableObject
    {
        public string buildingName = "Docks des Suds";
        public StatusStyle statusStyle;
        public List<RoomDefinition> rooms = new();

        [Header("Sources de données")]
        public bool useMock = true;
        public bool fallbackToMockOnError = true;
        public List<ApiEndpoint> apis = new();
        [Min(1)] public int requestTimeoutSeconds = 5;

        [Header("Rafraîchissement")]
        [Tooltip("0 = manuel uniquement (bouton)")]
        [Min(0)] public float autoRefreshSeconds = 30f;

        public RoomDefinition Find(string code)
            => rooms.Find(r => string.Equals(r.code, code, StringComparison.OrdinalIgnoreCase));
    }
}
