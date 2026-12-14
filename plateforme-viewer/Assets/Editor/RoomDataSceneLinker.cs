using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Associe automatiquement les assets RoomData aux objets de la scène
/// dont le nom correspond au roomCode.
/// </summary>
public static class RoomDataSceneLinker
{
    private const string RoomDataFolder = "Assets/ScriptableObjects/ImportedRooms";

    [MenuItem("Plateforme/Associer les salles de la scène aux fiches RoomData")]
    public static void LinkRoomsToScene()
    {
        Scene activeScene = SceneManager.GetActiveScene();

        if (!activeScene.IsValid() || !activeScene.isLoaded)
        {
            Debug.LogError("Aucune scène valide n'est actuellement ouverte.");
            return;
        }

        if (!AssetDatabase.IsValidFolder(RoomDataFolder))
        {
            Debug.LogError(
                "Aucune fiche importée. Lance d'abord l'import JSON depuis le menu Plateforme.");
            return;
        }

        string[] assetGuids = AssetDatabase.FindAssets(
            "t:RoomData", new[] { RoomDataFolder });

        if (assetGuids.Length == 0)
        {
            Debug.LogError(
                "Aucune fiche RoomData trouvée dans " + RoomDataFolder + ".");
            return;
        }

        var roomDataByCode = new Dictionary<string, RoomData>(
            StringComparer.OrdinalIgnoreCase);

        foreach (string assetGuid in assetGuids)
        {
            string assetPath = AssetDatabase.GUIDToAssetPath(assetGuid);
            RoomData roomData = AssetDatabase.LoadAssetAtPath<RoomData>(assetPath);

            if (roomData == null || string.IsNullOrWhiteSpace(roomData.roomCode))
            {
                Debug.LogWarning("Fiche RoomData ignorée car son roomCode est vide : " + assetPath);
                continue;
            }

            string roomCode = roomData.roomCode.Trim();

            if (roomDataByCode.ContainsKey(roomCode))
            {
                Debug.LogError("Plusieurs fiches RoomData utilisent le code " + roomCode + ".");
                return;
            }

            roomDataByCode.Add(roomCode, roomData);
        }

        var matchedCodes = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        int linkedObjectCount = 0;
        bool sceneChanged = false;

        foreach (GameObject rootObject in activeScene.GetRootGameObjects())
        {
            Transform[] sceneTransforms = rootObject.GetComponentsInChildren<Transform>(true);

            foreach (Transform sceneTransform in sceneTransforms)
            {
                string objectName = sceneTransform.gameObject.name.Trim();

                if (!roomDataByCode.TryGetValue(objectName, out RoomData roomData))
                {
                    continue;
                }

                RoomController controller = sceneTransform.GetComponent<RoomController>();

                if (controller == null)
                {
                    controller = Undo.AddComponent<RoomController>(sceneTransform.gameObject);
                    sceneChanged = true;
                }

                if (AddColliderIfMissing(sceneTransform.gameObject))
                {
                    sceneChanged = true;
                }

                if (controller.roomData != roomData)
                {
                    Undo.RecordObject(controller, "Associer la fiche RoomData");
                    controller.roomData = roomData;
                    EditorUtility.SetDirty(controller);
                    sceneChanged = true;
                }

                matchedCodes.Add(roomData.roomCode);
                linkedObjectCount++;
            }
        }

        foreach (KeyValuePair<string, RoomData> entry in roomDataByCode)
        {
            if (!matchedCodes.Contains(entry.Key))
            {
                Debug.LogWarning(
                    "Aucun objet de la scène ne porte le nom " + entry.Key + ".");
            }
        }

        if (sceneChanged)
        {
            EditorSceneManager.MarkSceneDirty(activeScene);
            Debug.Log(
                linkedObjectCount + " objet(s) associé(s). Enregistre la scène avec Ctrl+S (Windows) ou Cmd+S (Mac).");
        }
        else if (linkedObjectCount == 0)
        {
            Debug.LogWarning(
                "Aucun objet n'a été associé. Vérifie que le nom des objets correspond aux roomCode du JSON.");
        }
        else
        {
            Debug.Log(
                "Aucune modification nécessaire : " + linkedObjectCount + " objet(s) sont déjà associés.");
        }
    }

    private static bool AddColliderIfMissing(GameObject target)
    {
        if (target.GetComponent<Collider>() != null)
        {
            return false;
        }

        MeshFilter meshFilter = target.GetComponent<MeshFilter>();

        if (meshFilter != null && meshFilter.sharedMesh != null)
        {
            MeshCollider meshCollider = Undo.AddComponent<MeshCollider>(target);
            meshCollider.sharedMesh = meshFilter.sharedMesh;
            EditorUtility.SetDirty(meshCollider);
            return true;
        }

        Undo.AddComponent<BoxCollider>(target);
        return true;
    }
}
