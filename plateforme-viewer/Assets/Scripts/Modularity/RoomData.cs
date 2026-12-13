using UnityEngine;

/// <summary>
/// Configuration statique d'une salle.
/// Les informations qui changent (occupation, événements) viendront des API
/// et seront gérées séparément.
/// </summary>
[CreateAssetMenu(fileName = "NewRoom", menuName = "Plateforme/Room Data")]
public class RoomData : ScriptableObject
{
    [Header("Identification")]
    [Tooltip("Code unique utilisé pour retrouver cette salle, par exemple TEST-A.")]
    public string roomCode;

    [Tooltip("Nom affiché à l'utilisateur.")]
    public string roomName;

    [Header("Informations générales")]
    [Min(0)]
    public int capacity;

    [Tooltip("Exemple : salle de concert, salle de réunion.")]
    public string roomType;

    [Header("Repérage dans la scène (valeurs provisoires possibles)")]
    public Vector3 roomPosition;

    [Tooltip("Dimensions indicatives : largeur (X), hauteur (Y), profondeur (Z).")]
    public Vector3 roomSize = Vector3.one;
}
