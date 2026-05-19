using WebClient.Data.Chats.Conversation;

namespace WebClient.Data.Chats.Message
{
    public class CreateMessageRequest
    {
        public string conversationId { get; set; }
        public string senderId { get; set; }
        public string content { get; set; }
        public string type { get; set; }
        public List<FileSchema> files { get; set; }
        public string replyMessageId { get; set; }
        public bool isPrivate { get; set; }
    }


    public class Messages
    {
        public List<MessageDetail> messages { get; set; } = new List<MessageDetail>();
    }
    public class MessageDetail
    {
        public string _id { get; set; }
        public string conversationId { get; set; }
        public string content { get; set; }
        public List<FileSchema> files { get; set; }
        public bool isRecall { get; set; }
        public List<string> deleteBys { get; set; }
        public List<string> savedBys { get; set; }
        public string senderId { set; get; }
        public List<string> readBys { get; set; }
        public bool includeLink { get; set; }
        public string type { get; set; }
        public List<LikedBy> likedBys { get; set; }
        public int likeCount { get; set; } = 0;
        public DateTime createdAt { get; set; }
        public DateTime updatedAt { get; set; }
        public string normalizedContent { get; set; }

        public string roomId { set; get; }
        public string userId { set; get; }
        public string message { set; get; }
        public DateTime timestamp { set; get; }
        public ReplyMessage replyMessage { set; get; }


        public PreviewUrlMessage? previewUrlMessage { set; get; }
    }

    public class ReplyMessage
    {
        public string _id { get; set; }
        public string senderId { get; set; }
        public List<string> deleteBys { get; set; }
        public string content { get; set; }
        public List<FileSchema> files { get; set; }
        public bool includeLink { get; set; }
        public DateTime createdAt { get; set; }
    }
    public class LikedBy
    {
        public string _id { get; set; }
        public string userId { get; set; }
        public string action { get; set; }

    }
    public class ReactionMessageRequest
    {
        public string conversationId { get; set; }
        public string messageId { get; set; }
        public string userId { get; set; }
        public string action { get; set; }
    }
    public class GetConversationMediaRequest
    {
        public string conversationId { get; set; }
        public string type { get; set; } = "image";
        public string userId { get; set; }
        public int page { get; set; } = 1;
        public int limit { get; set; } = 10;
    }



    public class ReactionMessageResponse : DeleteConversationResponse;
    public class PinMessageResponse : DeleteConversationResponse
    {
        public PinMessageDetailResponse data { get; set; }
    }
    public class PinMessageDetailResponse : DeleteConversationResponse
    {
        public List<string> participantIds { get; set; }
        public string type { get; set; }
        public List<string> pinnedBys { get; set; }
        public List<string> messagePinnedId { get; set; }
        public string createById { get; set; }
        public bool isPrivate { get; set; }
        public bool isDeleted { get; set; }
        public string _id { get; set; }
        public List<ConversationSetting> settings { get; set; }
        public DateTime createdAt { get; set; }
        public DateTime updatedAt { get; set; }
        public int version { get; set; }
        public MessageDetail lastMessage { get; set; }
        public List<Participant> participants { get; set; }
    }


    public class UnPinMessageResponse : PinMessageResponse
    {
    }

    public class FileSchema
    {
        public string url { get; set; }
        public string fileName { get; set; }
        public string fileId { get; set; } // file id for server updated
        // public long fileSize { get; set; }
        // public int height { get; set; } = 0;
        // public int width { get; set; } = 0;
        // public string thumbnail { get; set; } = "";
        public string type { get; set; } = "none";
    }


    public class PreviewUrlMessage
    {
        public string title { get; set; }
        public string description { get; set; }
        public string image { get; set; }
        public string weburl { get; set; }
}
    public enum ChatFileType
    {
        image,
        video,
        document,
        none,
        audio
    }
}
