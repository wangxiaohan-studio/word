namespace Shared.Messages
{
    public class LoginRequest : BaseMessage
    {
        public LoginRequest()
        {
            Type = MessageType.LoginRequest;
            // 给字符串属性设置默认值，消除警告
            Username = string.Empty;
            Password = string.Empty;
        }

        public string Username { get; set; }
        public string Password { get; set; }
    }
}