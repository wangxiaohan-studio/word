using System.Net;
using System.Net.Sockets;
using Shared.Messages;
using Shared.Models;

namespace Server.Networking
{
    public class TcpServer
    {
        // 1. 修复CS8618：_listener声明为可空，或在构造时初始化
        private TcpListener? _listener;
        private readonly List<ClientConnection> _clients = new List<ClientConnection>();
        private readonly object _clientsLock = new object();

        // 2. 修复CS8618：事件声明为可空，允许不订阅时为null
        public event Action<ClientConnection>? ClientConnected;
        public event Action<ClientConnection>? ClientDisconnected;
        public event Action<ClientConnection, BaseMessage>? MessageReceived;

        public int Port { get; }

        public TcpServer(int port)
        {
            Port = port;
        }

        public void Start()
        {
            _listener = new TcpListener(IPAddress.Any, Port);
            _listener.Start();
            Console.WriteLine($"TCP服务器已启动，监听端口: {Port}");
            AcceptClients();
        }

        private async void AcceptClients()
        {
            while (true)
            {
                try
                {
                    // 3. 修复可能的NullReference：加空判断
                    if (_listener == null)
                    {
                        Console.WriteLine("服务器未启动，无法接受客户端");
                        break;
                    }

                    var tcpClient = await _listener.AcceptTcpClientAsync();
                    var client = new ClientConnection(tcpClient);
                    client.MessageReceived += OnMessageReceived;
                    client.Disconnected += OnClientDisconnected;

                    lock (_clientsLock)
                    {
                        _clients.Add(client);
                    }

                    // 事件调用时用?.Invoke避免null异常
                    ClientConnected?.Invoke(client);
                    Console.WriteLine($"客户端已连接: {client.IpAddress}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"接受客户端失败: {ex.Message}");
                    break;
                }
            }
        }

        private void OnMessageReceived(ClientConnection client, BaseMessage message)
        {
            MessageReceived?.Invoke(client, message);
        }

        private void OnClientDisconnected(ClientConnection client)
        {
            lock (_clientsLock)
            {
                _clients.Remove(client);
            }

            ClientDisconnected?.Invoke(client);
            Console.WriteLine($"客户端已断开连接: {client.IpAddress}");
        }

        // 4. 修复CS8625：excludeClient声明为可空
        public void Broadcast(BaseMessage message, ClientConnection? excludeClient = null)
        {
            lock (_clientsLock)
            {
                foreach (var client in _clients)
                {
                    if (client != excludeClient && client.IsConnected)
                    {
                        client.SendMessage(message);
                    }
                }
            }
        }

        public void SendToUser(User user, BaseMessage message)
        {
            lock (_clientsLock)
            {
                var client = _clients.FirstOrDefault(c => c.User?.Id == user.Id);
                if (client != null && client.IsConnected)
                {
                    client.SendMessage(message);
                }
            }
        }

        public void Stop()
        {
            _listener?.Stop();
            lock (_clientsLock)
            {
                foreach (var client in _clients)
                {
                    client.Disconnect();
                }
                _clients.Clear();
            }
        }

        public int GetOnlineCount()
        {
            lock (_clientsLock)
            {
                return _clients.Count;
            }
        }

        public List<User> GetOnlineUsers()
        {
            lock (_clientsLock)
            {
                return _clients.Where(c => c.User != null).Select(c => c.User!).ToList();
            }
        }
    }
}