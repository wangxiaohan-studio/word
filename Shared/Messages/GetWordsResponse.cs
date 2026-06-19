using Shared.Models;

namespace Shared.Messages
{
    public class GetWordsResponse : BaseMessage
    {
        public GetWordsResponse()
        {
            Type = MessageType.GetWordsResponse;
        }
        
        public List<Word> Words { get; set; } = new List<Word>();
    }
}