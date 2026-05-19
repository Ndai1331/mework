using WebClient.Data.Chats.Message;

namespace WebClient.Data.Chats.Conversation
{
    public class Conversations
    {
        public List<Conversation> conversations { get; set; } = new List<Conversation>();
    }
    public class Conversation
    {
        public string _id { get; set; }
        public List<string> ParticipantIds { get; set; }
        public bool IsNewMessage { get; set; } = false;
        public string Type { get; set; }
        public ConversationInfo Info { get; set; }
        public List<string> PinnedBys { get; set; }
        public string CreateById { get; set; }
        public bool IsPrivate { get; set; }
        public List<ConversationSetting> Settings { get; set; }
        public DateTime UpdatedAt { get; set; }
        public LastMessage LastMessage { get; set; }
        public int UnreadCount { get; set; }
        public List<Participant> Participants { get; set; }
    }

    public class ConversationSetting
    {
        public string userId { get; set; }
        public ConversationSettingDetail settings { get; set; }
    }

    public class ConversationSettingDetail
    {
        public bool isNotify { get; set; }
    }

    public class ConversationInfo
    {
        public string title { get; set; }
        public string desc { get; set; }
        public Avatar avatar { get; set; }
    }
    public class AddMemberReq
    {
        public string conversationId { get; set; }
        public string userId { get; set; }
    }
    

    public class Avatar
    {
        public string url { get; set; }
        public string thumbnail { get; set; }
    }

    public class LastMessage
    {
        public string Id { get; set; }
        public string ConversationId { get; set; }
        public string Content { get; set; }
        public string SenderId { get; set; }
        public bool IsRecall { get; set; }
        public List<string> DeleteBys { get; set; }
        public List<string> SavedBys { get; set; }
        public List<string> ReadBys { get; set; }
        public bool IncludeLink { get; set; }
        public string Type { get; set; }
        public List<LikedBy> LikedBys { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public string NormalizedContent { get; set; }
        public int Version { get; set; }
    }

    public class Participant
    {
        public string ID { get; set; }
        public string FullName { get; set; }
        public string UserCode { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string AvatarURL { get; set; }
        public string PhoneNumber { get; set; }
    }

    public class ChatResponse
    {
        public string message { get; set; } = string.Empty;
        public Conversation conversation { get; set; } = default!;
    }
    public class DeleteConversationResponse : ChatResponse
    {
    }

    public class UpdateConversationDetailResponse: ChatResponse
    {
        public Conversation data { get; set; } = default!;
    }
}
