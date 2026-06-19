using System;
using System.Net.Sockets;
using System.Text;
using Shared.Messages;
using Shared.Models;

namespace Server.Networking
{
    public class ClientConnection
    {
        private readonly TcpClient _tcpClient;
        private readonly NetworkStream _stream;
        private readonly byte[] _buffer = new byte[4096];
        private readonly StringBuilder _receivedData = new StringBuilder();
        private bool _disposed;

        public User? User { get; set; }
        public string IpAddress { get; }
        public bool IsConnected => !_disposed && _tcpClient?.Connected == true;

        public event Action<ClientConnection, BaseMessage>? MessageReceived;
        public event Action<ClientConnection>? Disconnected;

        public ClientConnection(TcpClient tcpClient)
        {
            _tcpClient = tcpClient ?? throw new ArgumentNullException(nameof(tcpClient));
            IpAddress = tcpClient.Client.RemoteEndPoint?.ToString() ?? "Unknown";
            _stream = tcpClient.GetStream();
            StartReading();
        }

        private void StartReading()
        {
            if (_disposed || !IsConnected) return;

            try
            {
                _stream.BeginRead(_buffer, 0, _buffer.Length, OnRead, null);
            }
            catch
            {
                Disconnect();
            }
        }

        private void OnRead(IAsyncResult ar)
        {
            if (_disposed) return;

            try
            {
                int bytesRead = _stream.EndRead(ar);
                if (bytesRead == 0)
                {
                    Disconnect();
                    return;
                }

                string data = Encoding.UTF8.GetString(_buffer, 0, bytesRead);
                _receivedData.Append(data);

                ProcessMessages();
                StartReading();
            }
            catch
            {
                Disconnect();
            }
        }

        private void ProcessMessages()
        {
            if (_disposed) return;

            while (true)
            {
                string buffer = _receivedData.ToString();
                int delimiterIndex = buffer.IndexOf("|||");

                if (delimiterIndex == -1)
                    break;

                // 取出完整消息
                string messageJson = buffer.Substring(0, delimiterIndex);

                // 保留剩余数据
                _receivedData.Clear();
                _receivedData.Append(buffer.Substring(delimiterIndex + 3));

                // 关键：打印收到的完整JSON，方便调试
                Console.WriteLine($"[{IpAddress}] 收到消息: {messageJson}");

                try
                {
                    var baseMessage = BaseMessage.Deserialize(messageJson);
                    if (baseMessage != null)
                    {
                        MessageReceived?.Invoke(this, baseMessage);
                    }
                    else
                    {
                        Console.WriteLine($"[{IpAddress}] 消息反序列化失败: {messageJson}");
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"[{IpAddress}] 处理消息异常: {ex.Message}\nJSON: {messageJson}");
                }
            }
        }

        public void SendMessage(BaseMessage message)
        {
            if (_disposed || !IsConnected) return;

            try
            {
                string json = message.Serialize() + "|||";
                byte[] data = Encoding.UTF8.GetBytes(json);
                _stream.Write(data, 0, data.Length);
            }
            catch
            {
                Disconnect();
            }
        }

        public void Disconnect()
        {
            if (_disposed) return;
            _disposed = true;

            try
            {
                _stream?.Close();
                _tcpClient?.Close();
            }
            finally
            {
                Disconnected?.Invoke(this);
            }
        }
    }
}