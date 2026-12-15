using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using UnityEngine;
using UnityEngine.Networking;

namespace PlateformeViewer.Data
{
    /// <summary>GET {baseUrl}/rooms et GET {baseUrl}/rooms/{code}.</summary>
    public class ApiRoomDataSource : IRoomDataSource
    {
        readonly string _baseUrl;
        readonly int _timeout;
        public string Name { get; }

        public ApiRoomDataSource(string name, string baseUrl, int timeoutSeconds = 5)
        {
            Name = name;
            _baseUrl = baseUrl.TrimEnd('/');
            _timeout = timeoutSeconds;
        }

        async Awaitable<string> Get(string path)
        {
            using var req = UnityWebRequest.Get($"{_baseUrl}/{path}");
            req.timeout = _timeout;
            req.SetRequestHeader("Accept", "application/json");
            await req.SendWebRequest();
            if (req.result != UnityWebRequest.Result.Success)
                throw new Exception($"{Name} : {req.error} ({path})");
            return req.downloadHandler.text;
        }

        public async Awaitable<RoomData> GetRoomAsync(string code)
        {
            var json = await Get($"rooms/{UnityWebRequest.EscapeURL(code)}");
            try { return JsonConvert.DeserializeObject<RoomData>(json); }
            catch (Exception e) { throw new Exception($"{Name} : JSON invalide pour {code} ({e.Message})"); }
        }

        public async Awaitable<List<string>> GetRoomCodesAsync()
        {
            var json = await Get("rooms");
            var list = new List<string>();
            try
            {
                var token = Newtonsoft.Json.Linq.JToken.Parse(json);
                var arr = token is Newtonsoft.Json.Linq.JObject o && o["rooms"] != null ? o["rooms"] : token;
                foreach (var it in arr)
                    list.Add(it.Type == Newtonsoft.Json.Linq.JTokenType.String ? (string)it : (string)it["code"]);
            }
            catch (Exception e) { throw new Exception($"{Name} : liste de salles illisible ({e.Message})"); }
            return list;
        }
    }
}
