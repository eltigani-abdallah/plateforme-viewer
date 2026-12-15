using System;
using System.Collections;
using System.Globalization;
using UnityEngine;
using UnityEngine.Networking;

/// <summary>
/// Interroge l'API pour obtenir les informations dynamiques d'une salle.
/// Ce composant ne remplace pas le fournisseur JSON de secours.
/// </summary>
public class RoomApiProvider : MonoBehaviour
{
    [SerializeField]
    [Tooltip("Adresse de base de l'API. Exemple local : http://localhost:8080/api/v1")]
    private string apiBaseUrl = "http://localhost:8080/api/v1";

    /// <summary>
    /// Demande à l'API les informations d'une salle, puis transmet le résultat.
    /// La réponse arrive plus tard car une requête réseau prend du temps.
    /// </summary>
    public void GetRoomData(string roomCode, Action<RoomLiveData> onComplete)
    {
        if (string.IsNullOrWhiteSpace(roomCode))
        {
            Debug.LogWarning("RoomApiProvider : le code de salle est vide.", this);
            onComplete?.Invoke(null);
            return;
        }

        StartCoroutine(RequestRoom(roomCode.Trim(), onComplete));
    }

    private IEnumerator RequestRoom(string roomCode, Action<RoomLiveData> onComplete)
    {
        string url = apiBaseUrl.TrimEnd('/') + "/rooms/" + UnityWebRequest.EscapeURL(roomCode);

        using (UnityWebRequest request = UnityWebRequest.Get(url))
        {
            request.timeout = 10;
            yield return request.SendWebRequest();

            if (request.result != UnityWebRequest.Result.Success)
            {
                Debug.LogWarning(
                    "RoomApiProvider : demande échouée pour " + roomCode +
                    " (HTTP " + request.responseCode + ") : " + request.error,
                    this);
                onComplete?.Invoke(null);
                yield break;
            }

            ApiRoomResponse response = JsonUtility.FromJson<ApiRoomResponse>(request.downloadHandler.text);
            if (response == null || response.room == null)
            {
                Debug.LogWarning("RoomApiProvider : la réponse reçue ne contient pas de salle.", this);
                onComplete?.Invoke(null);
                yield break;
            }

            RoomLiveData liveData = ConvertToRoomLiveData(response.room);
            Debug.Log("RoomApiProvider : données reçues pour " + liveData.roomCode + ".", this);
            onComplete?.Invoke(liveData);
        }
    }

    /// <summary>
    /// Adapte le format de l'API au format déjà utilisé par l'interface Unity.
    /// </summary>
    private static RoomLiveData ConvertToRoomLiveData(ApiRoom room)
    {
        return new RoomLiveData
        {
            roomCode = room.code,
            isOccupied = string.Equals(room.status, "occupied", StringComparison.OrdinalIgnoreCase),
            currentEvent = room.current_event != null ? room.current_event.title : "",
            nextEvent = FormatNextEvent(room.next_event)
        };
    }

    private static string FormatNextEvent(ApiEvent nextEvent)
    {
        if (nextEvent == null || string.IsNullOrWhiteSpace(nextEvent.title))
        {
            return "";
        }

        DateTime startTime;
        if (DateTime.TryParse(
                nextEvent.start,
                CultureInfo.InvariantCulture,
                DateTimeStyles.RoundtripKind,
                out startTime))
        {
            return nextEvent.title + " - " + startTime.ToLocalTime().ToString("HH:mm");
        }

        return nextEvent.title;
    }

    // Ces classes décrivent uniquement la forme de la réponse HTTP de l'API.
    [Serializable]
    private class ApiRoomResponse
    {
        public ApiRoom room;
    }

    [Serializable]
    private class ApiRoom
    {
        public string code;
        public string status;
        public ApiEvent current_event;
        public ApiEvent next_event;
    }

    [Serializable]
    private class ApiEvent
    {
        public string title;
        public string start;
    }
}
