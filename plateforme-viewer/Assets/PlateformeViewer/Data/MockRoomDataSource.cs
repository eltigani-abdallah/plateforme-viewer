using System;
using System.Collections.Generic;
using UnityEngine;

namespace PlateformeViewer.Data
{
    /// <summary>Données fictives proches du format réel. Le statut dépend de l'heure pour voir les changements.</summary>
    public class MockRoomDataSource : IRoomDataSource
    {
        readonly IEnumerable<string> _codes;
        public string Name => "Mock";
        public MockRoomDataSource(IEnumerable<string> codes) { _codes = codes; }

        public async Awaitable<List<string>> GetRoomCodesAsync()
        {
            await Awaitable.NextFrameAsync();
            return new List<string>(_codes);
        }

        public async Awaitable<RoomData> GetRoomAsync(string code)
        {
            await Awaitable.NextFrameAsync();
            var now = DateTime.UtcNow;
            int seed = Math.Abs(code.GetHashCode()) % 7;
            // alterne libre/occupé toutes les ~2 minutes, décalé par salle
            bool occupied = ((int)(now.TimeOfDay.TotalMinutes / 2) + seed) % 3 != 0;
            var start = now.AddMinutes(-30);
            var end = now.AddMinutes(60);
            RoomEvent Ev(string t, string who, DateTime s, DateTime e) => new RoomEvent
            { title = t, organizer = who, start = s.ToString("o"), end = e.ToString("o") };

            var next = Ev("Cours Base de données", "Mme Martin", end.AddMinutes(30), end.AddMinutes(150));
            var room = new Room
            {
                code = code, name = $"Salle {code}", capacity = 20 + seed * 10,
                type = seed % 2 == 0 ? "Cours" : "TP",
                status = occupied ? StatusIds.Occupied : StatusIds.Free,
                currentEvent = occupied ? Ev("Cours Architecture Logicielle", "M. Dupont", start, end) : null,
                nextEvent = next,
                scheduleToday = new List<RoomEvent>
                {
                    occupied ? Ev("Cours Architecture Logicielle", "M. Dupont", start, end) : null, next
                }
            };
            room.scheduleToday.RemoveAll(e => e == null);
            return new RoomData { timestamp = now.ToString("o"), room = room };
        }
    }
}
