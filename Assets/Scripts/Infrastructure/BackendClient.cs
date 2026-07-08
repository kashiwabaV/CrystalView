using System;
using System.Text;
using NativeWebSocket;
using UnityEngine;

namespace CrystalView.Infrastructure
{
    public class BackendClient : MonoBehaviour
    {
        [SerializeField] private string serverUrl = "ws://localhost:8765";

        private WebSocket _webSocket;

        private async void Start()
        {
            _webSocket = new WebSocket(serverUrl);

            _webSocket.OnOpen += () =>
            {
                Debug.Log("[BackendClient] Pythonサーバーに接続しました");
                SendTestMessage();
            };
            _webSocket.OnError += error => Debug.LogError($"[BackendClient] エラー: {error}");
            _webSocket.OnClose += code => Debug.Log($"[BackendClient] 接続が切断されました: {code}");
            _webSocket.OnMessage += bytes =>
            {
                var json = Encoding.UTF8.GetString(bytes);
                Debug.Log($"[BackendClient] 受信: {json}");
            };

            await _webSocket.Connect();
        }

        private async void SendTestMessage()
        {
            var payload = new ChatMessage
            {
                type = "chat_message",
                timestamp = DateTime.Now.ToString("s"),
                source = "unity",
                message = "疎通確認用のテストメッセージ",
            };
            var json = JsonUtility.ToJson(payload);
            await _webSocket.SendText(json);
            Debug.Log($"[BackendClient] 送信: {json}");
        }

        private async void OnApplicationQuit()
        {
            if (_webSocket != null)
            {
                await _webSocket.Close();
            }
        }

        [Serializable]
        private class ChatMessage
        {
            public string type;
            public string timestamp;
            public string source;
            public string message;
        }
    }
}
