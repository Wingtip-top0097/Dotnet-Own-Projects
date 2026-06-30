using Newtonsoft.Json;

namespace FCMmobileNotification.Models
{
    public class FirebaseModel
    {
        [JsonProperty(PropertyName = "to")]
        public string To { get; set; }

        [JsonProperty(PropertyName = "data")]
        public NotificationModel Data { get; set; }
    }
}
