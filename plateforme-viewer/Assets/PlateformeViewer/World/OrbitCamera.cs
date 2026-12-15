using UnityEngine;
using UnityEngine.InputSystem;

namespace PlateformeViewer.World
{
    /// <summary>Caméra orbitale : clic droit = tourner, molette = zoom, clic milieu = déplacer.</summary>
    public class OrbitCamera : MonoBehaviour
    {
        [SerializeField] Transform target;
        [SerializeField] float distance = 30f, minDistance = 5f, maxDistance = 120f;
        [SerializeField] float rotateSpeed = 0.25f, panSpeed = 0.05f, zoomSpeed = 0.02f;
        float _yaw = 45f, _pitch = 45f;
        Vector3 _focus;

        void Start() { _focus = target ? target.position : Vector3.zero; Apply(); }

        void LateUpdate()
        {
            var m = Mouse.current; if (m == null) return;
            var d = m.delta.ReadValue();
            if (m.rightButton.isPressed)
            { _yaw += d.x * rotateSpeed; _pitch = Mathf.Clamp(_pitch - d.y * rotateSpeed, 5f, 89f); }
            if (m.middleButton.isPressed)
                _focus += (-transform.right * d.x - transform.up * d.y) * panSpeed * (distance / 30f);
            distance = Mathf.Clamp(distance - m.scroll.ReadValue().y * zoomSpeed * distance, minDistance, maxDistance);
            Apply();
        }

        void Apply()
        {
            var rot = Quaternion.Euler(_pitch, _yaw, 0);
            transform.SetPositionAndRotation(_focus - rot * Vector3.forward * distance, rot);
        }
    }
}
