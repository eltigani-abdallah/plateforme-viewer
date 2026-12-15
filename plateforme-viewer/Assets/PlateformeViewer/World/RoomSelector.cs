using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;
using PlateformeViewer.Data;
using PlateformeViewer.Services;

namespace PlateformeViewer.World
{
    public class RoomSelector : MonoBehaviour
    {
        public static event Action<RoomData> OnRoomSelected;
        public static event Action OnSelectionCleared;

        [SerializeField] Camera cam;
        [SerializeField] UIDocument hud;
        [SerializeField] RoomDataService dataService;
        [SerializeField] float dragThreshold = 6f;

        Vector2 _downPos;

        void Reset() => cam = Camera.main;

        void Update()
        {
            var mouse = Mouse.current;
            if (mouse == null || cam == null) return;

            if (mouse.leftButton.wasPressedThisFrame) _downPos = mouse.position.ReadValue();
            if (!mouse.leftButton.wasReleasedThisFrame) return;

            var p = mouse.position.ReadValue();
            if ((p - _downPos).magnitude > dragThreshold) return; // c'était un drag caméra

            if (hud != null && hud.rootVisualElement?.panel != null)
            {
                var panelPos = RuntimePanelUtils.ScreenToPanel(
                    hud.rootVisualElement.panel, new Vector2(p.x, Screen.height - p.y));
                if (hud.rootVisualElement.panel.Pick(panelPos) != null) return;
            }

            if (Physics.Raycast(cam.ScreenPointToRay(p), out var hit)
                && hit.collider.GetComponentInParent<RoomView>() is { } room)
                OnRoomSelected?.Invoke(dataService.GetRoom(room.Code));
            else
                OnSelectionCleared?.Invoke();
        }

        /// <summary>Permet à d'autres scripts (ex: liste du HUD) de sélectionner une salle.</summary>
        public static void Select(RoomData d) => OnRoomSelected?.Invoke(d);
    }
}
