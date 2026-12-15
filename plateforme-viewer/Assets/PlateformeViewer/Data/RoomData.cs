using System;
using System.Collections.Generic;
using System.Globalization;
using Newtonsoft.Json;

namespace PlateformeViewer.Data
{
    [Serializable]
    public class RoomEvent
    {
        public string title;
        public string start;
        public string end;
        public string organizer;

        public bool TryGetTimes(out DateTime s, out DateTime e)
        {
            var ok1 = TryParse(start, out s);
            var ok2 = TryParse(end, out e);
            return ok1 && ok2;
        }

        public static bool TryParse(string iso, out DateTime local)
        {
            local = default;
            if (string.IsNullOrWhiteSpace(iso)) return false;
            if (!DateTime.TryParse(iso, CultureInfo.InvariantCulture,
                    DateTimeStyles.AdjustToUniversal | DateTimeStyles.AssumeUniversal, out var utc)) return false;
            local = utc.ToLocalTime();
            return true;
        }

        public string TimeRange()
            => TryGetTimes(out var s, out var e) ? $"{s:HH:mm}–{e:HH:mm}" : "--:--";
    }

    [Serializable]
    public class Room
    {
        public string code;
        public string name;
        public int capacity;
        public string type;
        public string status;
        [JsonProperty("current_event")] public RoomEvent currentEvent;
        [JsonProperty("next_event")] public RoomEvent nextEvent;
        [JsonProperty("schedule_today")] public List<RoomEvent> scheduleToday;
    }

    [Serializable]
    public class RoomData
    {
        public string timestamp;
        public Room room;

        /// <summary>Retourne une version sûre (jamais de null) de la donnée brute.</summary>
        public static RoomData Sanitize(RoomData d, string fallbackCode)
        {
            d ??= new RoomData();
            d.room ??= new Room();
            if (string.IsNullOrWhiteSpace(d.room.code)) d.room.code = fallbackCode;
            if (string.IsNullOrWhiteSpace(d.room.name)) d.room.name = d.room.code;
            if (string.IsNullOrWhiteSpace(d.room.status)) d.room.status = StatusIds.Unknown;
            d.room.status = d.room.status.Trim().ToLowerInvariant();
            if (d.room.capacity < 0) d.room.capacity = 0;
            d.room.scheduleToday ??= new List<RoomEvent>();
            return d;
        }

        public static RoomData Unknown(string code) => Sanitize(new RoomData { room = new Room { code = code } }, code);
    }

    public static class StatusIds
    {
        public const string Free = "free";
        public const string Occupied = "occupied";
        public const string Unknown = "unknown";
    }
}
