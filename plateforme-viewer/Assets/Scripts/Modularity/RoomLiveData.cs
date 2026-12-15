using System;

/// <summary>
/// Informations temporaires d'une salle : occupation et événements.
/// Cette structure correspond aux données reçues du JSON ou, plus tard, d'une API.
/// </summary>
[Serializable]
public class RoomLiveData
{
    public string roomCode;
    public bool isOccupied;
    public string currentEvent;
    public string nextEvent;
}

/// <summary>
/// Enveloppe nécessaire pour que JsonUtility lise une liste de salles.
/// </summary>
[Serializable]
public class RoomLiveDataCollection
{
    public RoomLiveData[] rooms;
}
