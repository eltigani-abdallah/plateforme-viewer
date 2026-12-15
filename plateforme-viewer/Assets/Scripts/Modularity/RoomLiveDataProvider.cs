using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Charge les informations temporaires depuis un JSON et les retrouve par code de salle.
/// </summary>
public class RoomLiveDataProvider : MonoBehaviour
{
    [SerializeField]
    [Tooltip("Fichier JSON de test contenant l'occupation et les événements des salles.")]
    private TextAsset jsonData;

    private readonly Dictionary<string, RoomLiveData> roomsByCode =
        new Dictionary<string, RoomLiveData>();

    private void Awake()
    {
        LoadData();
    }

    private void LoadData()
    {
        if (jsonData == null)
        {
            Debug.LogError("RoomLiveDataProvider : aucun fichier JSON n'est assigné.", this);
            return;
        }

        RoomLiveDataCollection collection =
            JsonUtility.FromJson<RoomLiveDataCollection>(jsonData.text);

        if (collection == null || collection.rooms == null)
        {
            Debug.LogError("RoomLiveDataProvider : le JSON ne contient pas de liste 'rooms'.", this);
            return;
        }

        roomsByCode.Clear();

        foreach (RoomLiveData room in collection.rooms)
        {
            if (room == null || string.IsNullOrWhiteSpace(room.roomCode))
            {
                continue;
            }

            string normalizedCode = room.roomCode.Trim().ToUpperInvariant();
            roomsByCode[normalizedCode] = room;
        }

        Debug.Log("Données temporaires chargées pour " + roomsByCode.Count + " salles.", this);
    }

    public bool TryGetRoomData(string roomCode, out RoomLiveData roomData)
    {
        if (string.IsNullOrWhiteSpace(roomCode))
        {
            roomData = null;
            return false;
        }

        return roomsByCode.TryGetValue(roomCode.Trim().ToUpperInvariant(), out roomData);
    }
}
