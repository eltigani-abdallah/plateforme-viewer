using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Affiche dans l'interface les informations de la salle sélectionnée.
/// </summary>
public class RoomInfoUI : MonoBehaviour
{
    [SerializeField]
    [Tooltip("Panneau qui contient les informations de la salle.")]
    private GameObject panel;

    [SerializeField]
    [Tooltip("Texte affiché à l'intérieur du panneau.")]
    private Text roomInfoText;

    private void Awake()
    {
        if (panel != null)
        {
            panel.SetActive(false);
        }
    }

    public void Show(RoomData roomData, RoomLiveData liveData)
    {
        if (roomData == null)
        {
            Debug.LogWarning("Impossible d'afficher une fiche RoomData vide.", this);
            return;
        }

        if (panel == null || roomInfoText == null)
        {
            Debug.LogError(
                "RoomInfoUI doit recevoir un Panel et un composant Text dans l'Inspector.",
                this);
            return;
        }

        string occupancyText = liveData == null
            ? "Indisponible"
            : liveData.isOccupied ? "Occupée" : "Libre";

        string currentEventText = liveData == null || string.IsNullOrWhiteSpace(liveData.currentEvent)
            ? "Aucun"
            : liveData.currentEvent;

        string nextEventText = liveData == null || string.IsNullOrWhiteSpace(liveData.nextEvent)
            ? "Aucun"
            : liveData.nextEvent;

        roomInfoText.text =
            "Salle : " + roomData.roomName + "\n" +
            "Code : " + roomData.roomCode + "\n" +
            "Type : " + roomData.roomType + "\n" +
            "Capacité : " + roomData.capacity + "\n" +
            "État : " + occupancyText + "\n" +
            "Événement en cours : " + currentEventText + "\n" +
            "Prochain événement : " + nextEventText;

        panel.SetActive(true);
    }
}
