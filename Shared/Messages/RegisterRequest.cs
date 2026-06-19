namespace Shared.Messages
{
    public class RegisterRequest : BaseMessage
    {
        public RegisterRequest()
        {
            Type = MessageType.RegisterRequest;
            // 给字符串属性设置默认值，消除警告
            Username = string.Empty;
            Password = string.Empty;
            Email = string.Empty;
        }

        public string Username { get; set; }
        public string Password { get; set; }
        public string Email { get; set; }
    }
}