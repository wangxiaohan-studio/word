namespace Shared.Messages
{
    public class LoginResponse : BaseMessage
    {
        public LoginResponse()
        {
            Type = MessageType.LoginResponse;
            // 给字符串属性设置默认值，消除警告
            Message = string.Empty;
            Username = string.Empty;
        }

        public bool Success { get; set; }
        public string Message { get; set; }
        public int UserId { get; set; }
        public string Username { get; set; }
    }
}