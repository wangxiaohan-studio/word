namespace Shared.Messages
{
    public class CheckInRequest : BaseMessage
    {
        public CheckInRequest()
        {
            Type = MessageType.CheckInRequest;
        }
        
        public int UserId { get; set; }
        public int WordsCount { get; set; }
        public int Score { get; set; }
    }
}