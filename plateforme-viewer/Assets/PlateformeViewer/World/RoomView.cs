using UnityEngine;
using PlateformeViewer.Services;

namespace PlateformeViewer.World
{
    /// <summary>À placer sur chaque salle du modèle. Colore la salle selon son statut.</summary>
    public class RoomView : MonoBehaviour
    {
        [SerializeField] string code;
        [SerializeField] Renderer[] renderers;
        [SerializeField, Range(0f, 1f)] float alpha = 0.85f;

        static readonly int BaseColor = Shader.PropertyToID("_BaseColor");
        static readonly int Color_ = Shader.PropertyToID("_Color");
        static readonly int Emission = Shader.PropertyToID("_EmissionColor");

        MaterialPropertyBlock _mpb;
        RoomDataService _service;

        public string Code { get => code; set => code = value; }

        void Reset() => renderers = GetComponentsInChildren<Renderer>();

        void OnEnable()
        {
            _service = FindFirstObjectByType<RoomDataService>();
            if (_service == null) return;
            _service.OnDataUpdated += Apply;
            Apply();
        }

        void OnDisable() { if (_service != null) _service.OnDataUpdated -= Apply; }

        void Apply()
        {
            if (_service == null || _service.Config.statusStyle == null) return;
            var status = _service.GetRoom(code).room.status;
            var c = _service.Config.statusStyle.Get(status).color;
            c.a = alpha;
            _mpb ??= new MaterialPropertyBlock();
            foreach (var r in renderers)
            {
                if (r == null) continue;
                r.GetPropertyBlock(_mpb);
                _mpb.SetColor(BaseColor, c);
                _mpb.SetColor(Color_, c);
                _mpb.SetColor(Emission, c * 0.4f);
                r.SetPropertyBlock(_mpb);
            }
        }
    }
}
