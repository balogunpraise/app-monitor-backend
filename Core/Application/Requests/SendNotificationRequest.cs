using System.Text.Json.Serialization;

namespace Core.Application.Requests
{
    public class SendNotificationRequest
    {
        [JsonPropertyName("from")]
        public string From { get; set; }
        [JsonPropertyName("to")]
        public List<string> To { get; set; }
        [JsonPropertyName("cc")]
        public List<string> Cc { get; set; }
        [JsonPropertyName("bcc")]
        public List<string> Bcc { get; set; }
        [JsonPropertyName("subject")]
        public string Subject { get; set; }
        [JsonPropertyName("messageBody")]
        public string MessageBody { get; set; }
        [JsonPropertyName("templateId")]
        public string TemplateId { get; set; }
        [JsonPropertyName("isHtml")]
        public bool IsHtml { get; set; }
        [JsonPropertyName("useTemplate")]
        public bool UseTemplate { get; set; }
        [JsonPropertyName("placeholders")]
        public List<object> PlaceHolders { get; set; }
        public List<AttachmentRequest> Attachments { get; set; }
    }

    public class AttachmentRequest
    {
        public string FileName { get; set; }
        public string Content { get; set; }
        public string ContentType { get; set; }
    }

    public class SendNotificationResponse
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public string Error { get; set; }
    }
}
