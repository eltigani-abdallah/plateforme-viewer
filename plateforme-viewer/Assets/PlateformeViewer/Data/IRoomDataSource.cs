using System.Collections.Generic;
using UnityEngine;

namespace PlateformeViewer.Data
{
    /// <summary>Une source de données de salles (API, mock, autre format...).</summary>
    public interface IRoomDataSource
    {
        string Name { get; }
        Awaitable<RoomData> GetRoomAsync(string roomCode);
        Awaitable<List<string>> GetRoomCodesAsync();
    }
}
