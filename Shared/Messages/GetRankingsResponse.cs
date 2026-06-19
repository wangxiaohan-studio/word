namespace Shared.Messages
{
    public class RankingItem
    {
        // 给Username设置默认值，消除CS8618警告
        public RankingItem()
        {
            Username = string.Empty;
        }

        public int Rank { get; set; }
        public string Username { get; set; }
        public int TotalScore { get; set; }
        public int CheckInDays { get; set; }
        public bool IsOnline { get; set; }
    }

    public class GetRankingsResponse : BaseMessage
    {
        public GetRankingsResponse()
        {
            Type = MessageType.GetRankingsResponse;
        }

        public List<RankingItem> Rankings { get; set; } = new List<RankingItem>();
    }
}