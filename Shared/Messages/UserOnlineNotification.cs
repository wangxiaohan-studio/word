namespace Shared.Messages
{
    public class UserOnlineNotification : BaseMessage
    {
        public UserOnlineNotification()
        {
            Type = MessageType.UserOnlineNotification;
            // 给Username设置默认值，消除警告
            Username = string.Empty;
        }

        public string Username { get; set; }
        public bool IsOnline { get; set; }
    }
}