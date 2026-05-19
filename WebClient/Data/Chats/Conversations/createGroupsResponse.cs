using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using WebClient.Data.Chats.Conversation;

namespace WebClient.Data.Chats.Groups
{
    public class CreateGroupResponse
    {
        public List<string> ParticipantIds { get; set; }
        public string Type { get; set; }
        public GroupInfo Info { get; set; }
        public List<string> PinnedBys { get; set; }
        public List<string> MessagePinnedId { get; set; }
        public string CreateById { get; set; }
        public bool IsPrivate { get; set; }
        public bool IsDeleted { get; set; }
        public string Id { get; set; }
        public List<ConversationSetting> Settings { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public int Version { get; set; }
        public List<Participant> Participants { get; set; }
    }
    public class CreateGroupRequest
    {
        [Required]
        public List<string> userIds { get; set; } = new List<string>();
        public string title { get; set; } = $"Nhóm {DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss")}";

        public string loginUserId { get; set; }
    }

    public class CreateChatOneToOneRequest
    {
        [Required]
        public Guid partnerGuidId { get; set; }
        [Required]
        public string loginUserId { get; set; }

        public string partnerId { get => partnerGuidId.ToString().ToLower(); }

    }
    public class GroupInfo
    {
        public string Title { get; set; }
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
}