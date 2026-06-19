namespace Shared.Messages
{
    public class GetFriendsCheckInRequest : BaseMessage
    {
        public GetFriendsCheckInRequest()
        {
            Type = MessageType.GetFriendsCheckInRequest;
        }
    }
}