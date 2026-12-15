using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using PlateformeViewer.Data;
using PlateformeViewer.Services;
using PlateformeViewer.World;

namespace PlateformeViewer.UI
{
    [RequireComponent(typeof(UIDocument))]
    public class HudController : MonoBehaviour
    {
        [SerializeField] RoomDataService dataService;

        VisualElement _root, _details, _legend;
        Label _building, _name, _meta, _status, _current, _next, _error, _source, _time;
        ScrollView _schedule, _list;
        TextField _search;

        readonly Dictionary<string, (VisualElement row, VisualElement dot, Label label)> _items = new();
        string _selectedCode;
        IVisualElementScheduledItem _errorHide;

        void OnEnable()
        {
            _root = GetComponent<UIDocument>().rootVisualElement;
            _details = _root.Q("details-panel");
            _legend = _root.Q("legend");
            _building = _root.Q<Label>("building-label");
            _name = _root.Q<Label>("room-name");
            _meta = _root.Q<Label>("room-meta");
            _status = _root.Q<Label>("room-status");
            _current = _root.Q<Label>("current-event");
            _next = _root.Q<Label>("next-event");
            _schedule = _root.Q<ScrollView>("schedule");
            _list = _root.Q<ScrollView>("rooms-list");
            _search = _root.Q<TextField>("search-field");
            _error = _root.Q<Label>("error-label");
            _source = _root.Q<Label>("source-label");
            _time = _root.Q<Label>("timestamp-label");

            _search.textEdition.placeholder = "Rechercher une salle...";
            _search.RegisterValueChangedCallback(e => FilterList(e.newValue));
            _root.Q<Button>("refresh-btn").clicked += OnRefreshClicked;
            _root.Q<Button>("close-btn").clicked += CloseDetails;

            _building.text = dataService.Config.buildingName;
            BuildLegend();
            BuildRoomList();

            RoomSelector.OnRoomSelected += ShowRoom;
            RoomSelector.OnSelectionCleared += CloseDetails;
            dataService.OnError += ShowError;
            dataService.OnDataUpdated += OnDataUpdated;
        }

        void OnDisable()
        {
            RoomSelector.OnRoomSelected -= ShowRoom;
            RoomSelector.OnSelectionCleared -= CloseDetails;
            if (dataService == null) return;
            dataService.OnError -= ShowError;
            dataService.OnDataUpdated -= OnDataUpdated;
        }

        void OnRefreshClicked() => dataService.RefreshAll();

        // ---------- Construction ----------
        void BuildLegend()
        {
            _legend.Clear();
            var style = dataService.Config.statusStyle;
            if (style == null) return;
            foreach (var e in style.entries)
            {
                var row = new VisualElement(); row.AddToClassList("legend__row");
                var dot = new VisualElement(); dot.AddToClassList("legend__dot");
                dot.style.backgroundColor = e.color;
                row.Add(dot); row.Add(new Label(e.label));
                _legend.Add(row);
            }
        }

        void BuildRoomList()
        {
            _list.Clear(); _items.Clear();
            foreach (var def in dataService.Config.rooms)
            {
                var code = def.code;
                var row = new VisualElement(); row.AddToClassList("room-item");
                var dot = new VisualElement(); dot.AddToClassList("room-item__dot");
                var label = new Label(string.IsNullOrEmpty(def.displayName) ? code : $"{code} · {def.displayName}");
                row.Add(dot); row.Add(label);
                row.RegisterCallback<ClickEvent>(_ => RoomSelector.Select(dataService.GetRoom(code)));
                _list.Add(row);
                _items[code] = (row, dot, label);
            }
        }

        void FilterList(string text)
        {
            text = (text ?? "").Trim().ToLowerInvariant();
            foreach (var kv in _items)
                kv.Value.row.style.display = text.Length == 0 || kv.Value.label.text.ToLowerInvariant().Contains(text)
                    ? DisplayStyle.Flex : DisplayStyle.None;
        }

        // ---------- Mises à jour ----------
        void OnDataUpdated()
        {
            _source.text = $"Source : {dataService.CurrentSourceName}";
            _time.text = $"Maj : {dataService.LastUpdate:HH:mm:ss}";

            var style = dataService.Config.statusStyle;
            foreach (var kv in _items)
            {
                var st = dataService.GetRoom(kv.Key).room.status;
                if (style != null) kv.Value.dot.style.backgroundColor = style.Get(st).color;
            }
            // si une salle est ouverte, on la met à jour avec les nouvelles données
            if (_selectedCode != null && !_details.ClassListContains("hidden"))
                ShowRoom(dataService.GetRoom(_selectedCode));
        }

        void ShowRoom(RoomData d)
        {
            d = RoomData.Sanitize(d, "?");
            var r = d.room;
            _selectedCode = r.code;

            foreach (var kv in _items) kv.Value.row.EnableInClassList("room-item--selected", kv.Key == r.code);

            _name.text = r.name;
            _meta.text = $"{r.code} • {(string.IsNullOrEmpty(r.type) ? "Type inconnu" : r.type)} • {r.capacity} places";

            var style = dataService.Config.statusStyle;
            var entry = style != null ? style.Get(r.status) : default;
            _status.text = string.IsNullOrEmpty(entry.label) ? r.status : entry.label;
            _status.style.color = style != null ? entry.color : Color.white;

            _current.text = Describe(r.currentEvent, "Aucun événement en cours");
            _next.text = Describe(r.nextEvent, "Pas d'événement suivant");

            _schedule.Clear();
            if (r.scheduleToday.Count == 0) _schedule.Add(new Label("Rien de prévu aujourd'hui"));
            foreach (var e in r.scheduleToday)
                if (e != null) _schedule.Add(new Label($"{e.TimeRange()}  {e.title}"));

            _details.RemoveFromClassList("hidden");
        }

        static string Describe(RoomEvent e, string empty)
        {
            if (e == null || string.IsNullOrWhiteSpace(e.title)) return empty;
            var who = string.IsNullOrWhiteSpace(e.organizer) ? "" : $"\n{e.organizer}";
            return $"{e.title}\n{e.TimeRange()}{who}";
        }

        void CloseDetails()
        {
            _selectedCode = null;
            _details.AddToClassList("hidden");
            foreach (var kv in _items) kv.Value.row.RemoveFromClassList("room-item--selected");
        }

        void ShowError(string msg)
        {
            _error.text = msg;
            _error.RemoveFromClassList("hidden");
            _errorHide?.Pause();
            _errorHide = _root.schedule.Execute(() => _error.AddToClassList("hidden")).StartingIn(6000);
        }
    }
}
