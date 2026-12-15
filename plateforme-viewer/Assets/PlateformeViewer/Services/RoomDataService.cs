using System;
using System.Collections.Generic;
using UnityEngine;
using PlateformeViewer.Config;
using PlateformeViewer.Data;

namespace PlateformeViewer.Services
{
    public class RoomDataService : MonoBehaviour
    {
        [SerializeField] BuildingConfig config;

        readonly Dictionary<string, RoomData> _rooms = new(StringComparer.OrdinalIgnoreCase);
        readonly List<IRoomDataSource> _sources = new();
        bool _refreshing;
        float _timer;

        public BuildingConfig Config => config;
        public string CurrentSourceName { get; private set; } = "-";
        public DateTime LastUpdate { get; private set; }
        public bool IsRefreshing => _refreshing;

        public event Action OnDataUpdated;
        public event Action<string> OnError;

        void Awake() => BuildSources();

        void Start() => RefreshAll();

        void Update()
        {
            if (config == null || config.autoRefreshSeconds <= 0) return;
            _timer += Time.unscaledDeltaTime;
            if (_timer >= config.autoRefreshSeconds) RefreshAll();
        }

        void BuildSources()
        {
            _sources.Clear();
            var codes = config.rooms.ConvertAll(r => r.code);
            if (!config.useMock)
                foreach (var api in config.apis)
                    if (!string.IsNullOrWhiteSpace(api.baseUrl))
                        _sources.Add(new ApiRoomDataSource(api.name, api.baseUrl, config.requestTimeoutSeconds));
            if (config.useMock || config.fallbackToMockOnError || _sources.Count == 0)
                _sources.Add(new MockRoomDataSource(codes));
        }

        public RoomData GetRoom(string code)
            => _rooms.TryGetValue(code ?? "", out var d) ? d : RoomData.Unknown(code);

        public async void RefreshAll()
        {
            if (_refreshing || config == null) return;
            _refreshing = true; _timer = 0;
            try
            {
                var errors = new List<string>();
                IRoomDataSource used = null;

                foreach (var def in config.rooms)
                {
                    RoomData data = null;
                    foreach (var src in _sources)
                    {
                        try
                        {
                            data = RoomData.Sanitize(await src.GetRoomAsync(def.code), def.code);
                            used = src; break;
                        }
                        catch (Exception e) { errors.Add(e.Message); }
                    }
                    _rooms[def.code] = data ?? RoomData.Unknown(def.code);
                }

                CurrentSourceName = used != null ? used.Name : "Aucune";
                LastUpdate = DateTime.Now;
                if (errors.Count > 0)
                {
                    var distinct = new HashSet<string>(errors);
                    OnError?.Invoke($"{distinct.Count} erreur(s) : " + string.Join(" | ", distinct));
                }
                OnDataUpdated?.Invoke();
            }
            catch (Exception e) { OnError?.Invoke(e.Message); }
            finally { _refreshing = false; }
        }
    }
}
