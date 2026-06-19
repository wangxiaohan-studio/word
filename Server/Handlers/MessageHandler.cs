using Server.Networking;
using Server.Services;
using Shared.Messages;
using Shared.Models;
using System.Security.Cryptography;
using System.Text;

namespace Server.Handlers
{
    public class MessageHandler
    {
        private DbService _dbService;
        private TcpServer _tcpServer;
        
        public MessageHandler(DbService dbService, TcpServer tcpServer)
        {
            _dbService = dbService;
            _tcpServer = tcpServer;
        }
        
        public void HandleMessage(ClientConnection client, BaseMessage message)
        {
            try
            {
                switch (message.Type)
                {
                    case MessageType.LoginRequest:
                        HandleLogin(client, (LoginRequest)message);
                        break;
                    case MessageType.RegisterRequest:
                        HandleRegister(client, (RegisterRequest)message);
                        break;
                    case MessageType.GetWordsRequest:
                        HandleGetWords(client, (GetWordsRequest)message);
                        break;
                    case MessageType.CheckInRequest:
                        HandleCheckIn(client, (CheckInRequest)message);
                        break;
                    case MessageType.GetRankingsRequest:
                        HandleGetRankings(client, (GetRankingsRequest)message);
                        break;
                    case MessageType.GetFriendsCheckInRequest:
                        HandleGetFriendsCheckIn(client);
                        break;
                }
            }
            catch (Exception ex)
            {
                client.SendMessage(new ErrorMessage { Error = ex.Message });
            }
        }
        
        private void HandleLogin(ClientConnection client, LoginRequest request)
        {
            var user = _dbService.GetUserByUsername(request.Username);
            
            if (user == null)
            {
                client.SendMessage(new LoginResponse { Success = false, Message = "用户不存在" });
                return;
            }
            
            if (!VerifyPassword(request.Password, user.PasswordHash))
            {
                client.SendMessage(new LoginResponse { Success = false, Message = "密码错误" });
                return;
            }
            
            user.IsOnline = true;
            _dbService.UpdateUser(user);
            client.User = user;
            
            client.SendMessage(new LoginResponse
            {
                Success = true,
                Message = "登录成功",
                UserId = user.Id,
                Username = user.Username
            });
            
            _tcpServer.Broadcast(new UserOnlineNotification
            {
                Username = user.Username,
                IsOnline = true
            }, client);
            
            Console.WriteLine($"{user.Username} 登录成功");
        }
        
        private void HandleRegister(ClientConnection client, RegisterRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Username) || request.Username.Length < 3)
            {
                client.SendMessage(new RegisterResponse { Success = false, Message = "用户名至少需要3个字符" });
                return;
            }
            
            if (string.IsNullOrWhiteSpace(request.Password) || request.Password.Length < 6)
            {
                client.SendMessage(new RegisterResponse { Success = false, Message = "密码至少需要6个字符" });
                return;
            }
            
            if (_dbService.UsernameExists(request.Username))
            {
                client.SendMessage(new RegisterResponse { Success = false, Message = "用户名已存在" });
                return;
            }
            
            var user = new User
            {
                Username = request.Username,
                PasswordHash = HashPassword(request.Password),
                Email = request.Email,
                CreatedAt = DateTime.Now
            };
            
            _dbService.AddUser(user);
            
            client.SendMessage(new RegisterResponse { Success = true, Message = "注册成功" });
            Console.WriteLine($"新用户注册: {request.Username}");
        }
        
        private void HandleGetWords(ClientConnection client, GetWordsRequest request)
        {
            var words = _dbService.GetRandomWords(request.Count, request.CategoryId);
            client.SendMessage(new GetWordsResponse { Words = words });
        }
        
        private void HandleCheckIn(ClientConnection client, CheckInRequest request)
        {
            var user = _dbService.GetUserById(request.UserId);
            if (user == null)
            {
                client.SendMessage(new CheckInResponse { Success = false, Message = "用户不存在" });
                return;
            }
            
            var record = new CheckInRecord
            {
                UserId = request.UserId,
                WordsCount = request.WordsCount,
                Score = request.Score,
                CheckInTime = DateTime.Now
            };
            
            _dbService.AddCheckInRecord(record);
            
            int totalDays = _dbService.GetTotalCheckInDays(request.UserId);
            int streak = _dbService.GetCurrentStreak(request.UserId);
            
            client.SendMessage(new CheckInResponse
            {
                Success = true,
                Message = "打卡成功",
                TotalDays = totalDays,
                Streak = streak
            });
            
            Console.WriteLine($"{user.Username} 打卡成功，背诵 {request.WordsCount} 个单词，得分 {request.Score}");
        }
        
        private void HandleGetRankings(ClientConnection client, GetRankingsRequest request)
        {
            var totalScores = _dbService.GetUserTotalScores();
            var checkInDays = _dbService.GetUserCheckInDays();
            var onlineUsers = _tcpServer.GetOnlineUsers();
            
            var rankings = _dbService.GetAllUsers()
                .Select(u => new RankingItem
                {
                    Username = u.Username,
                    TotalScore = totalScores.TryGetValue(u.Id, out int score) ? score : 0,
                    CheckInDays = checkInDays.TryGetValue(u.Id, out int days) ? days : 0,
                    IsOnline = onlineUsers.Any(ou => ou.Id == u.Id)
                })
                .OrderByDescending(r => r.TotalScore)
                .ThenByDescending(r => r.CheckInDays)
                .Take(request.TopN)
                .Select((r, i) => new RankingItem
                {
                    Rank = i + 1,
                    Username = r.Username,
                    TotalScore = r.TotalScore,
                    CheckInDays = r.CheckInDays,
                    IsOnline = r.IsOnline
                })
                .ToList();
            
            client.SendMessage(new GetRankingsResponse { Rankings = rankings });
        }

        private void HandleGetFriendsCheckIn(ClientConnection client)
        {
            try
            {
                var todayRecords = _dbService.GetTodayCheckInRecords();
                var onlineUsers = _tcpServer.GetOnlineUsers();

                var friendsCheckIn = todayRecords
                    .Select(r => new FriendsCheckInItem
                    {
                        // 保留你的空值兜底
                        Username = r.User?.Username ?? "未知用户",
                        WordsCount = r.WordsCount,
                        CheckInTime = r.CheckInTime,
                        IsOnline = onlineUsers.Any(u => u.Id == r.UserId)
                    })
                    .OrderByDescending(r => r.CheckInTime)
                    .ToList();

                client.SendMessage(new GetFriendsCheckInResponse { FriendsCheckIn = friendsCheckIn });
            }
            catch (Exception ex)
            {
                // 打印错误，避免服务器崩溃
                Console.WriteLine($"[错误] HandleGetFriendsCheckIn 失败: {ex.Message}");
                // 发送错误消息给客户端，而不是直接断开
                client.SendMessage(new ErrorMessage { Error = "获取好友签到记录失败" });
            }
        }

        private string HashPassword(string password)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
                StringBuilder builder = new StringBuilder();
                foreach (byte b in bytes)
                {
                    builder.Append(b.ToString("x2"));
                }
                return builder.ToString();
            }
        }
        
        private bool VerifyPassword(string password, string hash)
        {
            string hashedPassword = HashPassword(password);
            return hashedPassword == hash;
        }
        
        public void HandleClientDisconnected(ClientConnection client)
        {
            if (client.User != null)
            {
                client.User.IsOnline = false;
                _dbService.UpdateUser(client.User);
                
                _tcpServer.Broadcast(new UserOnlineNotification
                {
                    Username = client.User.Username,
                    IsOnline = false
                });
                
                Console.WriteLine($"{client.User.Username} 已离线");
            }
        }
    }
}