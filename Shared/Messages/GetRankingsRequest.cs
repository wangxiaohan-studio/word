namespace Shared.Messages
{
    public class GetRankingsRequest : BaseMessage
    {
        public GetRankingsRequest()
        {
            Type = MessageType.GetRankingsRequest;
        }
        
        public int TopN { get; set; } = 10;
    }
}