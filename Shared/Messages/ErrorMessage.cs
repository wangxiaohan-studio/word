namespace Shared.Messages
{
    public class ErrorMessage : BaseMessage
    {
        public ErrorMessage()
        {
            Type = MessageType.Error;
            // 给Error一个默认值，消除警告
            Error = string.Empty;
        }

        public string Error { get; set; }
    }
}