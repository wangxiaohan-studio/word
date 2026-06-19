namespace Shared.Messages
{
    public class FriendsCheckInItem
    {
        // 方案1：给Username设置默认值（推荐，与你项目其他类保持一致）
        public FriendsCheckInItem()
        {
            Username = string.Empty;
        }

        public string Username { get; set; }
        public int WordsCount { get; set; }
        public DateTime CheckInTime { get; set; }
        public bool IsOnline { get; set; }
    }

    public class GetFriendsCheckInResponse : BaseMessage
    {
        public GetFriendsCheckInResponse()
        {
            Type = MessageType.GetFriendsCheckInResponse;
        }

        public List<FriendsCheckInItem> FriendsCheckIn { get; set; } = new List<FriendsCheckInItem>();
    }
}