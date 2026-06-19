using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;

namespace Shared.Messages
{
    [JsonConverter(typeof(JsonInheritanceConverter), nameof(Type))]
    public class BaseMessage
    {
        public MessageType Type { get; set; }

        public string Serialize()
        {
            try
            {
                JObject jobj = JObject.FromObject(this);
                jobj["Type"] = (int)Type;
                return jobj.ToString(Formatting.None);
            }
            catch
            {
                return string.Empty;
            }
        }

        public static BaseMessage? Deserialize(string json)
        {
            if (string.IsNullOrWhiteSpace(json)) return null;
            try
            {
                return JsonConvert.DeserializeObject<BaseMessage>(json);
            }
            catch
            {
                return null;
            }
        }
    }

    public class JsonInheritanceConverter : JsonConverter
    {
        private readonly string _typeKey;
        public JsonInheritanceConverter(string typeKey)
        {
            _typeKey = typeKey;
        }

        public override bool CanConvert(Type objectType)
        {
            return typeof(BaseMessage).IsAssignableFrom(objectType);
        }

        public override object? ReadJson(JsonReader reader, Type objectType, object? existingValue, JsonSerializer serializer)
        {
            if (reader.TokenType == JsonToken.Null) return null;

            JObject jObj = JObject.Load(reader);
            // 兼容大写Type / 小写type 双字段
            int typeVal = 0;
            if (jObj.TryGetValue("Type", out var t1)) typeVal = (int)t1;
            else if (jObj.TryGetValue("type", out var t2)) typeVal = (int)t2;

            Type? targetType = (MessageType)typeVal switch
            {
                MessageType.LoginRequest => typeof(LoginRequest),
                MessageType.LoginResponse => typeof(LoginResponse),
                MessageType.RegisterRequest => typeof(RegisterRequest),
                MessageType.RegisterResponse => typeof(RegisterResponse),
                MessageType.GetWordsRequest => typeof(GetWordsRequest),
                MessageType.GetWordsResponse => typeof(GetWordsResponse),
                MessageType.CheckInRequest => typeof(CheckInRequest),
                MessageType.CheckInResponse => typeof(CheckInResponse),
                MessageType.GetRankingsRequest => typeof(GetRankingsRequest),
                MessageType.GetRankingsResponse => typeof(GetRankingsResponse),
                MessageType.GetFriendsCheckInRequest => typeof(GetFriendsCheckInRequest),
                MessageType.GetFriendsCheckInResponse => typeof(GetFriendsCheckInResponse),
                MessageType.UserOnlineNotification => typeof(UserOnlineNotification),
                MessageType.Error => typeof(ErrorMessage),
                _ => null
            };

            if (targetType == null) return null;
            return jObj.ToObject(targetType);
        }

        public override void WriteJson(JsonWriter writer, object? value, JsonSerializer serializer)
        {
            serializer.Serialize(writer, value);
        }

        public override bool CanWrite => false;
    }
}