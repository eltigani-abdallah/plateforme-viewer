using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

/// <summary>
/// Lit les salles de rooms.json et crée ou met à jour leurs assets RoomData.
/// Ce script fonctionne uniquement dans l'éditeur Unity.
/// </summary>
public static class RoomDataJsonImporter
{
    private const string JsonFileName = "rooms.json";
    private const string OutputFolder = "Assets/ScriptableObjects/ImportedRooms";

    [MenuItem("Plateforme/Importer les salles depuis JSON")]
    public static void ImportRooms()
    {
        string jsonPath = Path.Combine(Application.dataPath, "Data", JsonFileName);

        if (!File.Exists(jsonPath))
        {
            Debug.LogError("Fichier JSON introuvable : " + jsonPath);
            return;
        }

        string jsonText;

        try
        {
            jsonText = File.ReadAllText(jsonPath);
        }
        catch (Exception exception)
        {
            Debug.LogError("Impossible de lire rooms.json : " + exception.Message);
            return;
        }

        RoomDataCollection collection;

        try
        {
            collection = JsonUtility.FromJson<RoomDataCollection>(jsonText);
        }
        catch (Exception exception)
        {
            Debug.LogError("Le JSON n'a pas pu être lu : " + exception.Message);
            return;
        }

        if (collection == null || collection.rooms == null || collection.rooms.Length == 0)
        {
            Debug.LogError("rooms.json ne contient aucune salle dans la liste 'rooms'.");
            return;
        }

        EnsureOutputFolderExists();

        var importedCodes = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        int importedCount = 0;

        foreach (RoomDataJson room in collection.rooms)
        {
            if (room == null || string.IsNullOrWhiteSpace(room.roomCode))
            {
                Debug.LogWarning("Une entrée a été ignorée car son roomCode est vide.");
                continue;
            }

            string roomCode = room.roomCode.Trim();

            if (!importedCodes.Add(roomCode))
            {
                Debug.LogWarning("Code de salle en double, entrée ignorée : " + roomCode);
                continue;
            }

            string assetPath = OutputFolder + "/" + MakeSafeFileName(roomCode) + ".asset";
            RoomData roomAsset = AssetDatabase.LoadAssetAtPath<RoomData>(assetPath);

            if (roomAsset == null)
            {
                roomAsset = ScriptableObject.CreateInstance<RoomData>();
                roomAsset.name = roomCode;
                CopyJsonValues(room, roomAsset);
                AssetDatabase.CreateAsset(roomAsset, assetPath);
            }
            else
            {
                CopyJsonValues(room, roomAsset);
                EditorUtility.SetDirty(roomAsset);
            }

            importedCount++;
        }

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        Debug.Log(importedCount + " fiche(s) RoomData importée(s) dans " + OutputFolder + ".");
    }

    private static void CopyJsonValues(RoomDataJson source, RoomData destination)
    {
        destination.roomCode = source.roomCode.Trim();
        destination.roomName = source.roomName;
        destination.capacity = source.capacity;
        destination.roomType = source.roomType;
        destination.roomPosition = source.roomPosition;

        // Si roomSize est absent ou entièrement à zéro, on garde une taille par défaut.
        destination.roomSize = source.roomSize == Vector3.zero ? Vector3.one : source.roomSize;
    }

    private static void EnsureOutputFolderExists()
    {
        if (!AssetDatabase.IsValidFolder("Assets/ScriptableObjects"))
        {
            AssetDatabase.CreateFolder("Assets", "ScriptableObjects");
        }

        if (!AssetDatabase.IsValidFolder(OutputFolder))
        {
            AssetDatabase.CreateFolder("Assets/ScriptableObjects", "ImportedRooms");
        }
    }

    private static string MakeSafeFileName(string value)
    {
        char[] invalidCharacters = Path.GetInvalidFileNameChars();
        char[] safeCharacters = value.ToCharArray();

        for (int i = 0; i < safeCharacters.Length; i++)
        {
            if (Array.IndexOf(invalidCharacters, safeCharacters[i]) >= 0)
            {
                safeCharacters[i] = '_';
            }
        }

        return new string(safeCharacters);
    }

    [Serializable]
    private class RoomDataCollection
    {
        public RoomDataJson[] rooms;
    }

    [Serializable]
    private class RoomDataJson
    {
        public string roomCode;
        public string roomName;
        public int capacity;
        public string roomType;
        public Vector3 roomPosition;
        public Vector3 roomSize;
    }
}
