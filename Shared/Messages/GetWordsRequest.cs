namespace Shared.Messages
{
    public class GetWordsRequest : BaseMessage
    {
        public GetWordsRequest()
        {
            Type = MessageType.GetWordsRequest;
        }
        
        public int Count { get; set; } = 10;
        public int? CategoryId { get; set; }
    }
}