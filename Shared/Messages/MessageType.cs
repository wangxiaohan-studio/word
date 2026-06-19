namespace Shared.Messages
{
    public enum MessageType
    {
        LoginRequest = 1,
        LoginResponse = 2,
        RegisterRequest = 3,
        RegisterResponse = 4,
        GetWordsRequest = 5,
        GetWordsResponse = 6,
        CheckInRequest = 7,
        CheckInResponse = 8,
        GetRankingsRequest = 9,
        GetRankingsResponse = 10,
        GetFriendsCheckInRequest = 11,
        GetFriendsCheckInResponse = 12,
        UserOnlineNotification = 13,
        Error = 99
    }
}