#if UNITY_EDITOR
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEngine;
using PlateformeViewer.Config;
using PlateformeViewer.World;

namespace PlateformeViewer.EditorTools
{
    public static class BuildingSetupTool
    {
        // Adapte ce motif si ton bâtiment utilise un autre nommage
        const string RoomPattern = @"^(VERT|BLEU|ROUGE)_\d+$";

        [MenuItem("Plateforme Viewer/Configurer le bâtiment depuis la sélection")]
        static void Setup()
        {
            var root = Selection.activeGameObject;
            if (root == null) { EditorUtility.DisplayDialog("Plateforme Viewer", "Sélectionne le modèle (docks) dans la Hierarchy.", "OK"); return; }

            var style = CreateOrLoad<StatusStyle>("Assets/PlateformeViewer/StatusStyle.asset");
            var config = CreateOrLoad<BuildingConfig>("Assets/PlateformeViewer/DocksConfig.asset");
            config.statusStyle = style;
            config.rooms.Clear();

            var rx = new Regex(RoomPattern);
            foreach (var t in root.GetComponentsInChildren<Transform>(true))
            {
                if (!rx.IsMatch(t.name)) continue;
                if (t.GetComponent<Collider>() == null && t.GetComponent<MeshFilter>() != null)
                    t.gameObject.AddComponent<MeshCollider>();
                var view = t.GetComponent<RoomView>() ?? t.gameObject.AddComponent<RoomView>();
                view.Code = t.name;
                config.rooms.Add(new RoomDefinition { code = t.name, displayName = t.name, sceneObjectName = t.name });
                EditorUtility.SetDirty(t.gameObject);
            }
            config.rooms.Sort((a, b) => EditorUtility.NaturalCompare(a.code, b.code));
            EditorUtility.SetDirty(config);
            AssetDatabase.SaveAssets();
            Debug.Log($"[Plateforme Viewer] {config.rooms.Count} salles configurées. Remplace ensuite les codes par ceux de l'API.");
            Selection.activeObject = config;
        }

        static T CreateOrLoad<T>(string path) where T : ScriptableObject
        {
            var a = AssetDatabase.LoadAssetAtPath<T>(path);
            if (a != null) return a;
            System.IO.Directory.CreateDirectory(System.IO.Path.GetDirectoryName(path));
            a = ScriptableObject.CreateInstance<T>();
            AssetDatabase.CreateAsset(a, path);
            return a;
        }
    }
}
#endif
