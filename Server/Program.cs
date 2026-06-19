using Server.Handlers;
using Server.Networking;
using Server.Services;

namespace Server
{
    class Program
    {
        static bool _isRunning = true;
        
        static void Main(string[] args)
        {
            Console.WriteLine("=== 单词背诵打卡系统 - TCP服务端 ===");
            
            var dbService = new DbService();
            var tcpServer = new TcpServer(8889);
            var messageHandler = new MessageHandler(dbService, tcpServer);
            
            tcpServer.ClientConnected += (client) =>
            {
                Console.WriteLine($"客户端连接: {client.IpAddress}");
                Console.WriteLine($"在线用户数: {tcpServer.GetOnlineCount()}");
            };
            
            tcpServer.ClientDisconnected += (client) =>
            {
                messageHandler.HandleClientDisconnected(client);
                Console.WriteLine($"客户端断开: {client.IpAddress}");
                Console.WriteLine($"在线用户数: {tcpServer.GetOnlineCount()}");
            };
            
            tcpServer.MessageReceived += (client, message) =>
            {
                messageHandler.HandleMessage(client, message);
            };
            
            tcpServer.Start();
            
            Console.WriteLine("服务端已启动，监听端口 8888...");
            Console.WriteLine("按 Ctrl+C 退出...");
            
            AppDomain.CurrentDomain.ProcessExit += (sender, e) =>
            {
                _isRunning = false;
                tcpServer.Stop();
                Console.WriteLine("服务端已停止");
            };
            
            while (_isRunning)
            {
                System.Threading.Thread.Sleep(100);
            }
        }
    }
}