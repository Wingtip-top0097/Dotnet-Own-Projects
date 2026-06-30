using Newtonsoft.Json;

namespace FCMmobileNotification.Models
{
    public class NotificationModel
    {

        [JsonProperty("title")]
        public string Title { get; set; }
        [JsonProperty("body")]
        public string Body { get; set; }
    }
}
