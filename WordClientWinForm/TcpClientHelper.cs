using CommonModel;
using Newtonsoft.Json;
using System;
using System.Net.Sockets;
using System.Text;
using System.Timers;

namespace WordClientWinForm
{
    /// <summary>
    /// 客户端全局TCP通信单例工具类
    /// 统一和服务端8899端口交互，自带心跳保活、全局登录用户缓存
    /// </summary>
    public class TcpClientHelper
    {
        // 单例唯一实例
        private static TcpClientHelper _instance;
        public static TcpClientHelper Instance => _instance ?? (_instance = new TcpClientHelper());

        // TCP底层对象
        private TcpClient _client;
        private NetworkStream _stream;

        // 服务端固定地址端口（和服务端Program端口严格统一8899）
        private readonly string _serverIp = "127.0.0.1";
        private readonly int _serverPort = 8899;

        // 全局缓存：当前登录用户，所有窗体直接读取
        public User CurrentLoginUser { get; set; }

        // 心跳定时器，3秒发送一次HeartBeat保活
        private readonly System.Timers.Timer _heartTimer;

        // 私有构造函数，禁止外部new，强制单例
        private TcpClientHelper()
        {
            _heartTimer = new System.Timers.Timer(3000);
            _heartTimer.Elapsed += SendHeartBeat;
            _heartTimer.AutoReset = true;
        }

        /// <summary>
        /// 连接服务端，成功开启心跳包
        /// </summary>
        /// <returns>true连接成功，false失败</returns>
        public bool ConnectServer()
        {
            try
            {
                _client = new TcpClient();
                _client.Connect(_serverIp, _serverPort);
                _stream = _client.GetStream();
                // 连接成功启动心跳
                _heartTimer.Start();
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        /// <summary>
        /// 定时发送心跳包，维持联机在线
        /// </summary>
        private void SendHeartBeat(object sender, ElapsedEventArgs e)
        {
            if (_client == null || !_client.Connected) return;
            TcpMessage heartMsg = new TcpMessage()
            {
                Cmd = CommandType.HeartBeat,
                UserId = CurrentLoginUser?.Id ?? 0
            };
            SendMessage(heartMsg);
        }

        /// <summary>
        /// 底层发送报文，无返回接收
        /// </summary>
        private void SendMessage(TcpMessage sendMsg)
        {
            try
            {
                string json = JsonConvert.SerializeObject(sendMsg);
                byte[] buffer = Encoding.UTF8.GetBytes(json);
                _stream.Write(buffer, 0, buffer.Length);
            }
            catch
            {
                // 通信异常自动断开
                CloseAllConnect();
            }
        }

        /// <summary>
        /// 发送报文并同步等待服务端返回结果
        /// </summary>
        public TcpMessage SendAndReceive(TcpMessage sendMsg)
        {
            // 校验连接状态
            if (_client == null || !_client.Connected || _stream == null)
            {
                return new TcpMessage() { Success = false, Msg = "未连接服务端，请重启客户端" };
            }
            try
            {
                // 发送请求
                string sendJson = JsonConvert.SerializeObject(sendMsg);
                byte[] sendBuf = Encoding.UTF8.GetBytes(sendJson);
                _stream.Write(sendBuf, 0, sendBuf.Length);

                // 接收返回数据
                byte[] recvBuf = new byte[8192];
                int len = _stream.Read(recvBuf, 0, recvBuf.Length);
                string recvJson = Encoding.UTF8.GetString(recvBuf, 0, len);

                // 反序列化为统一报文
                return JsonConvert.DeserializeObject<TcpMessage>(recvJson);
            }
            catch (Exception ex)
            {
                return new TcpMessage() { Success = false, Msg = $"通信失败：{ex.Message}" };
            }
        }

        /// <summary>
        /// 用户主动下线，发送Logout指令，关闭连接清空登录信息
        /// </summary>
        public void LogoutAndClose()
        {
            if (_client != null && _client.Connected)
            {
                TcpMessage logoutMsg = new TcpMessage()
                {
                    Cmd = CommandType.Logout,
                    UserId = CurrentLoginUser.Id
                };
                SendMessage(logoutMsg);
            }
            CloseAllConnect();
        }

        /// <summary>
        /// 彻底断开连接、关闭心跳、清空登录用户
        /// </summary>
        private void CloseAllConnect()
        {
            _heartTimer.Stop();
            CurrentLoginUser = null;
            _stream?.Close();
            _client?.Close();
            _instance = null;
        }
    }
}
