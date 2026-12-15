using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Relie un objet de la scène à la fiche de données de sa salle.
/// </summary>
[DisallowMultipleComponent]
public class RoomController : MonoBehaviour
{
    [Tooltip("Fiche RoomData associée à cet objet de salle.")]
    public RoomData roomData;

    private void Update()
    {
        if (Mouse.current == null || !Mouse.current.leftButton.wasPressedThisFrame)
        {
            return;
        }

        Camera mainCamera = Camera.main;

        if (mainCamera == null)
        {
            Debug.LogWarning("Aucune caméra taguée MainCamera n'a été trouvée.", this);
            return;
        }

        Vector2 mousePosition = Mouse.current.position.ReadValue();
        Ray ray = mainCamera.ScreenPointToRay(mousePosition);

        if (!Physics.Raycast(ray, out RaycastHit hit))
        {
            return;
        }

        RoomController clickedRoom = hit.collider.GetComponent<RoomController>();

        if (clickedRoom == null)
        {
            clickedRoom = hit.collider.GetComponentInParent<RoomController>();
        }

        if (clickedRoom != this)
        {
            return;
        }

        if (roomData == null)
        {
            Debug.LogWarning("Aucune fiche RoomData n'est liée à " + gameObject.name, this);
            return;
        }

        Debug.Log(
            "Salle sélectionnée : " + roomData.roomName +
            " | Code : " + roomData.roomCode +
            " | Type : " + roomData.roomType +
            " | Capacité : " + roomData.capacity,
            this);

        RoomInfoUI infoUI = FindFirstObjectByType<RoomInfoUI>();

        if (infoUI == null)
        {
            Debug.LogWarning("Aucun RoomInfoUI n'est présent dans la scène.", this);
            return;
        }

        RoomApiProvider apiProvider = FindFirstObjectByType<RoomApiProvider>();
        RoomLiveDataProvider jsonProvider = FindFirstObjectByType<RoomLiveDataProvider>();

        if (apiProvider == null)
        {
            // Sans composant API dans la scène, on utilise directement le JSON de secours.
            ShowJsonFallback(infoUI, jsonProvider);
            return;
        }

        // L'appel HTTP prend du temps : la suite s'exécute quand la réponse revient.
        apiProvider.GetRoomData(roomData.roomCode, liveData =>
        {
            if (liveData == null && jsonProvider != null)
            {
                // L'API n'a pas répondu : on essaie les données fictives du JSON.
                jsonProvider.TryGetRoomData(roomData.roomCode, out liveData);
            }

            infoUI.Show(roomData, liveData);
        });
    }

    private void ShowJsonFallback(RoomInfoUI infoUI, RoomLiveDataProvider jsonProvider)
    {
        RoomLiveData liveData = null;
        if (jsonProvider != null)
        {
            jsonProvider.TryGetRoomData(roomData.roomCode, out liveData);
        }

        infoUI.Show(roomData, liveData);
    }
}
