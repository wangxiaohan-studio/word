using CommonModel;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using System;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace TcpServer
{
    internal class Program
    {
        // 固定端口，客户端必须统一 8899
        private const int Port = 8899;
        private static TcpListener _listener;

        static void Main(string[] args)
        {
            Console.Title = "多人联机单词打卡系统 - 服务端";
            _listener = new TcpListener(IPAddress.Loopback, Port);
            _listener.Start();

            Console.WriteLine("=============================================");
            Console.WriteLine($"TCP服务启动成功，监听本地端口：{Port}");
            Console.WriteLine("等待客户端（用户）连接...");
            Console.WriteLine("支持多用户同时在线联机打卡");
            Console.WriteLine("=============================================\r\n");

            // 循环接收新客户端，无限多用户接入
            while (true)
            {
                TcpClient client = _listener.AcceptTcpClient();
                Console.WriteLine($"[连接] 新客户端联机接入");
                // 单独开线程处理当前用户，互不阻塞
                Task.Run(() => HandleSingleClient(client));
            }
        }

        /// <summary>
        /// 单个客户端独立通信循环（每个在线用户单独执行）
        /// </summary>
        private static void HandleSingleClient(TcpClient client)
        {
            NetworkStream stream = client.GetStream();
            byte[] buffer = new byte[8192];
            DBHelper db = new DBHelper();

            try
            {
                while (true)
                {
                    // 读取客户端发送报文
                    int len = stream.Read(buffer, 0, buffer.Length);
                    if (len <= 0) break; // 客户端主动关闭连接

                    string json = Encoding.UTF8.GetString(buffer, 0, len);
                    TcpMessage req = JsonConvert.DeserializeObject<TcpMessage>(json);
                    Console.WriteLine($"[指令] 收到客户端请求：{req.Cmd}");

                    // 分发业务逻辑
                    TcpMessage resp = DispatchRequest(req, db);

                    // 把结果发回客户端
                    string respJson = JsonConvert.SerializeObject(resp);
                    byte[] sendBuf = Encoding.UTF8.GetBytes(respJson);
                    stream.Write(sendBuf, 0, sendBuf.Length);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[异常] 用户通信中断：{ex.Message}");
            }
            finally
            {
                client.Close();
                Console.WriteLine($"[下线] 一名用户断开连接\r\n");
            }
        }

        /// <summary>
        /// 指令分发中心，匹配CommandType执行对应数据库业务
        /// </summary>
        private static TcpMessage DispatchRequest(TcpMessage req, DBHelper db)
        {
            TcpMessage resp = new TcpMessage();
            switch (req.Cmd)
            {
                // 1. 用户注册
                case CommandType.Register:
                    {
                        User regData = JsonConvert.DeserializeObject<User>(req.DataJson);
                        var res = db.Register(regData.UserName, regData.Password, regData.NickName);
                        resp.Success = res.ok;
                        resp.Msg = res.msg;
                        break;
                    }

                // 2. 用户登录
                case CommandType.Login:
                    {
                        User loginTemp = JsonConvert.DeserializeObject<User>(req.DataJson);
                        var res = db.Login(loginTemp.UserName, loginTemp.Password);
                        resp.Success = res.ok;
                        resp.Msg = res.msg;
                        if (res.user != null)
                        {
                            resp.DataJson = JsonConvert.SerializeObject(res.user);
                        }
                        break;
                    }

                // 3. 获取全部单词库
                case CommandType.GetAllWord:
                    {
                        var words = db.GetAllWords();
                        resp.Success = true;
                        resp.DataJson = JsonConvert.SerializeObject(words);
                        break;
                    }

                // 4. 提交当日打卡
                case CommandType.SubmitClock:
                    {
                        ClockRecord clock = JsonConvert.DeserializeObject<ClockRecord>(req.DataJson);
                        bool ok = db.SubmitClock(clock.UserId, clock.MemorizeNum);
                        resp.Success = ok;
                        resp.Msg = ok ? "打卡提交成功" : "打卡失败";
                        break;
                    }

                // 5. 获取今日所有人排行榜
                case CommandType.GetRank:
                    {
                        var rankList = db.GetTodayRank();
                        resp.Success = true;
                        resp.DataJson = JsonConvert.SerializeObject(rankList);
                        break;
                    }

                // 6. 查询指定用户全部打卡记录
                case CommandType.QueryUserClock:
                    {
                        var recordList = db.GetUserAllClock(req.UserId);
                        resp.Success = true;
                        resp.DataJson = JsonConvert.SerializeObject(recordList);
                        break;
                    }

                // 7. 心跳包（仅保活，无业务处理）
                case CommandType.HeartBeat:
                    resp.Success = true;
                    resp.Msg = "心跳正常";
                    break;

                // 8. 用户主动下线
                case CommandType.Logout:
                    resp.Success = true;
                    resp.Msg = "下线成功";
                    break;

                // 未知指令
                default:
                    resp.Success = false;
                    resp.Msg = "无效操作指令";
                    break;
            }
            return resp;
        }
    }
}