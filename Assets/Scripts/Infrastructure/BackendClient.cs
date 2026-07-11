using Cysharp.Threading.Tasks;
using NativeWebSocket;
using R3;
using System;
using System.Text;
using UnityEngine;

namespace CrystalView.Infrastructure
{
    /// <summary>Python↔Unity WebSocketメッセージのJSON仕様: docs/backend/chat.md §4</summary>
    public class BackendClient : MonoBehaviour
    {
        [SerializeField] private string serverUrl = "ws://localhost:8765";
        [SerializeField] private float reconnectDelaySeconds = 3f;

        private readonly Subject<StateUpdateMessage> _onStateUpdate = new();
        private readonly Subject<ChatReplyMessage> _onChatReply = new();
        private readonly Subject<NotificationUpdateMessage> _onNotificationUpdate = new();
        private readonly Subject<bool> _onConnectionChanged = new();

        public Observable<StateUpdateMessage> OnStateUpdate => _onStateUpdate;
        public Observable<ChatReplyMessage> OnChatReply => _onChatReply;
        public Observable<NotificationUpdateMessage> OnNotificationUpdate => _onNotificationUpdate;
        public Observable<bool> OnConnectionChanged => _onConnectionChanged;

        private WebSocket _webSocket;

        private void Awake()
        {
            Application.runInBackground = true;
        }

        private async void Start()
        {
            var token = destroyCancellationToken;
            while (!token.IsCancellationRequested)
            {
                await ConnectOnceAsync();

                if (token.IsCancellationRequested) break;

                try
                {
                    await UniTask.Delay(TimeSpan.FromSeconds(reconnectDelaySeconds), cancellationToken: token);
                }
                catch (OperationCanceledException)
                {
                    break;
                }
            }
        }

        private async UniTask ConnectOnceAsync()
        {
            _webSocket = new WebSocket(serverUrl);

            _webSocket.OnOpen += () =>
            {
                Debug.Log("[BackendClient] Pythonサーバーに接続しました");
                _onConnectionChanged.OnNext(true);
            };
            _webSocket.OnError += error => Debug.LogError($"[BackendClient] エラー: {error}");
            _webSocket.OnClose += code =>
            {
                Debug.Log($"[BackendClient] 接続が切断されました: {code}");
                _onConnectionChanged.OnNext(false);
            };
            _webSocket.OnMessage += bytes => HandleMessage(Encoding.UTF8.GetString(bytes));

            // Connect() は接続が閉じるまで内部で受信ループを回し続け、閉じたタイミングで完了する
            await _webSocket.Connect();
        }

        private void HandleMessage(string json)
        {
            Debug.Log($"[Receive]{json}");
            MessageEnvelope envelope;
            try
            {
                envelope = JsonUtility.FromJson<MessageEnvelope>(json);
            }
            catch (Exception e)
            {
                Debug.LogWarning($"[BackendClient] JSONパースに失敗しました: {json} ({e.Message})");
                return;
            }

            switch (envelope.type)
            {
                case "state_update":
                    _onStateUpdate.OnNext(JsonUtility.FromJson<StateUpdateMessage>(json));
                    break;
                case "chat_reply":
                    _onChatReply.OnNext(JsonUtility.FromJson<ChatReplyMessage>(json));
                    break;
                case "notification_update":
                    _onNotificationUpdate.OnNext(JsonUtility.FromJson<NotificationUpdateMessage>(json));
                    break;
                default:
                    Debug.LogWarning($"[BackendClient] 未対応のメッセージタイプ: {envelope.type}");
                    break;
            }
        }

        public async UniTaskVoid SendChatMessage(string message)
        {
            if (_webSocket == null || _webSocket.State != WebSocketState.Open)
            {
                Debug.LogWarning("[BackendClient] 未接続のため送信できません");
                return;
            }

            var payload = new ChatMessageOutgoing
            {
                timestamp = DateTime.Now.ToString("s"),
                message = message,
            };
            await _webSocket.SendText(JsonUtility.ToJson(payload));
        }

        private void OnDestroy()
        {
            _webSocket?.CancelConnection();
            _onStateUpdate.Dispose();
            _onChatReply.Dispose();
            _onNotificationUpdate.Dispose();
            _onConnectionChanged.Dispose();
        }

        private async void OnApplicationQuit()
        {
            if (_webSocket != null)
            {
                await _webSocket.Close();
            }
        }
    }

    // JsonUtility はフィールド名とJSONキーの完全一致でしかマッピングできないため、
    // 以下のメッセージ型はすべて docs/backend/chat.md §4 のJSONキーと同じ命名（snake_case）にしている。

    [Serializable]
    internal class MessageEnvelope
    {
        public string type;
    }

    [Serializable]
    public class StateUpdateMessage
    {
        public string type;
        public string timestamp;
        public string room;
        public string action;
        public string action_text;
        public CharacterParams @params;
        public string expression;
    }

    [Serializable]
    public class CharacterParams
    {
        public float hunger;
        public float fatigue;
        public float hygiene;
        public float focus;
    }

    [Serializable]
    public class ChatReplyMessage
    {
        public string type;
        public string timestamp;
        public string message;
        public string expression;
        public int unread_count;
    }

    [Serializable]
    public class NotificationUpdateMessage
    {
        public string type;
        public string timestamp;
        public int unread_count;
    }

    [Serializable]
    internal class ChatMessageOutgoing
    {
        public string type = "chat_message";
        public string timestamp;
        public string source = "unity";
        public string message;
    }
}
