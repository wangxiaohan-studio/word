namespace Shared.Messages
{
    public class CheckInResponse : BaseMessage
    {
        public CheckInResponse()
        {
            Type = MessageType.CheckInResponse;
            // 给Message一个默认值，消除警告
            Message = string.Empty;
        }

        public bool Success { get; set; }
        public string Message { get; set; }
        public int TotalDays { get; set; }
        public int Streak { get; set; }
    }
}