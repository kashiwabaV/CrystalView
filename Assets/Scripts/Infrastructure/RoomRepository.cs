using System;
using System.Collections.Generic;
using UnityEngine;

namespace CrystalView.Infrastructure
{
    [Serializable]
    public class RoomDefinition
    {
        public string room_id;
        public string name;
        public string[] suitable_actions;
        public string[] neighbors;
        public string layer;
        public int hallway_x;
        public bool chat_enabled;
        public bool hygiene_recovery;
    }

    // JsonUtility はトップレベルのJSON配列を直接パースできないため、ラッパーでくるむ。
    [Serializable]
    internal class RoomDefinitionListWrapper
    {
        public RoomDefinition[] rooms;
    }

    /// <summary>Resources/RoomLayout.json を読み込む。仕様: docs/data/rooms.md</summary>
    public class RoomRepository
    {
        private readonly Dictionary<string, RoomDefinition> _rooms;

        public RoomRepository()
        {
            _rooms = new Dictionary<string, RoomDefinition>();

            var textAsset = Resources.Load<TextAsset>("RoomLayout");
            if (textAsset == null)
            {
                Debug.LogError("[RoomRepository] Resources/RoomLayout.json が見つかりません");
                return;
            }

            var wrapper = JsonUtility.FromJson<RoomDefinitionListWrapper>("{\"rooms\":" + textAsset.text + "}");
            foreach (var room in wrapper.rooms)
            {
                _rooms[room.room_id] = room;
            }
        }

        public RoomDefinition GetRoom(string roomId)
        {
            return _rooms.TryGetValue(roomId, out var room) ? room : null;
        }
    }
}
