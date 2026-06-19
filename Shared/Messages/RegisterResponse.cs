namespace Shared.Messages
{
    public class RegisterResponse : BaseMessage
    {
        public RegisterResponse()
        {
            Type = MessageType.RegisterResponse;
            // 给Message设置默认值，消除警告
            Message = string.Empty;
        }

        public bool Success { get; set; }
        public string Message { get; set; }
    }
}