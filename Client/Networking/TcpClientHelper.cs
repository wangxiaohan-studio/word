using System;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using Shared.Messages;

namespace Client.Networking
{
    public class TcpClientHelper
    {
        private TcpClient? _tcpClient;
        private NetworkStream? _stream;
        private readonly byte[] _buffer = new byte[4096];
        private readonly StringBuilder _receivedData = new StringBuilder();

        public event Action<BaseMessage>? MessageReceived;
        public event Action? Disconnected;

        public bool IsConnected => _tcpClient?.Connected ?? false;

        public async Task<bool> Connect(string ip, int port)
        {
            try
            {
                _tcpClient = new TcpClient();
                await _tcpClient.ConnectAsync(ip, port);
                _stream = _tcpClient.GetStream();
                StartReading();
                return true;
            }
            catch
            {
                _tcpClient?.Close();
                _tcpClient = null;
                _stream = null;
                return false;
            }
        }

        private void StartReading()
        {
            if (_stream == null) return;
            try
            {
                _stream.BeginRead(_buffer, 0, _buffer.Length, OnRead, null);
            }
            catch
            {
                OnDisconnected();
            }
        }

        private void OnRead(IAsyncResult ar)
        {
            if (_stream == null) return;
            try
            {
                int bytesRead = _stream.EndRead(ar);
                if (bytesRead <= 0)
                {
                    OnDisconnected();
                    return;
                }

                string data = Encoding.UTF8.GetString(_buffer, 0, bytesRead);
                _receivedData.Append(data);
                ProcessMessages();
                StartReading();
            }
            catch
            {
                OnDisconnected();
            }
        }

        // 修复粘包逻辑，循环解析所有完整消息
        private void ProcessMessages()
        {
            while (true)
            {
                string allStr = _receivedData.ToString();
                int idx = allStr.IndexOf("|||");
                if (idx == -1) break;

                string json = allStr.Substring(0, idx);
                string left = allStr.Substring(idx + 3);

                _receivedData.Clear();
                _receivedData.Append(left);

                try
                {
                    var msg = BaseMessage.Deserialize(json);
                    if (msg != null)
                    {
                        MessageReceived?.Invoke(msg);
                    }
                }
                catch
                {
                    // 静默忽略错误包
                }
            }
        }

        public void SendMessage(BaseMessage message)
        {
            if (_stream == null || !IsConnected) return;
            try
            {
                string sendStr = message.Serialize() + "|||";
                byte[] sendBuf = Encoding.UTF8.GetBytes(sendStr);
                _stream.Write(sendBuf, 0, sendBuf.Length);
            }
            catch
            {
                OnDisconnected();
            }
        }

        private void OnDisconnected()
        {
            Disconnected?.Invoke();
        }

        public void Disconnect()
        {
            try
            {
                _stream?.Close();
                _tcpClient?.Close();
            }
            catch { }
            finally
            {
                _stream = null;
                _tcpClient = null;
            }
        }
    }
}