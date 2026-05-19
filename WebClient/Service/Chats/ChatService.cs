using WebClient.Data.Chats.Conversation;
using WebClient.Data.Chats.Groups;
using WebClient.Data.Chats.Message;
using WebClient.RequestHttp;

namespace WebClient.Service.Chats
{
    public interface IChatService
    {
        Task<WebClient.Data.Chats.Conversation.Conversations> GetListConversation(string userId, int page = 1, int pageSize = 10);
        Task<WebClient.Data.Chats.Conversation.Conversation> GetConversationById(string id);
        Task<Messages> GetListMessage(string conversationId, string userId, string messageId = null, int pageSize = 10, string direction = "older");
        Task<Conversation> CreateGroup(CreateGroupRequest req);
        Task<MessageDetail> CreateMessage(CreateMessageRequest req);
        Task<Conversation> CreateChatOneToOne(CreateChatOneToOneRequest req);
        Task MarkerReadMessage(string conversationId, string userId);
        Task<DeleteConversationResponse> DeleteConversation(string conversationId, string userId);
        Task<DeleteConversationResponse> DeleteMessage(string messageId, string userId);
        Task<PinMessageResponse> PinMessage(string conversationId, string messageId);
        Task<UnPinMessageResponse> UnpinMessage(string conversationId, string messageId);
        Task<ChatResponse> PinConversation(string conversationId, string userId);
        Task<ChatResponse> UnPinConversation(string conversationId, string userId);
        Task<ReactionMessageResponse> ReactionMessage(ReactionMessageRequest req);
        Task<Messages> GetConversationMedia(GetConversationMediaRequest req);
        Task<UpdateConversationDetailResponse> UpdateGroupInfo(string conversationId, string userId, ConversationInfo req);
        Task<Messages> SearchMessageInConversation(string conversationId, string userId, string keyword, int page = 1, int limit = 10);
        Task<Messages> SearchMessageAll(string userId, string keyword, int page = 1, int limit = 10);

    }
    public class ChatService : IChatService
    {
        public ChatService()
        {
        }
        public async Task<WebClient.Data.Chats.Conversation.Conversations> GetListConversation(string userId, int page = 1, int pageSize = 10)
        {
            return await RequestChatClient.GetAPIAsync<WebClient.Data.Chats.Conversation.Conversations>($"conversation/listConversations/{userId}?page={page}&limit={pageSize}");
        }
        public async Task<WebClient.Data.Chats.Conversation.Conversation> GetConversationById(string id)
        {
            return await RequestChatClient.GetAPIAsync<WebClient.Data.Chats.Conversation.Conversation>($"conversation/getDetail/{id}");
        }

        public async Task<Messages> GetListMessage(string conversationId, string userId, string messageId = null, int pageSize = 10, string direction = "older")
        {

            string builderUrl = !string.IsNullOrEmpty(messageId) ? $"conversation/listMessagesV2/{conversationId}?userId={userId}&messageId={messageId}&limit={pageSize}&direction={direction}" :
               $"conversation/listMessagesV2/{conversationId}?userId={userId}&limit={pageSize}&direction={direction}";
            return await RequestChatClient.GetAPIAsync<Messages>(builderUrl);
        }

        public async Task<Messages> GetListMessagePinned(string conversationId)
        {
            return await RequestChatClient.GetAPIAsync<Messages>($"conversation/message/pinned/{conversationId}");
        }

        public async Task<Conversation> CreateGroup(CreateGroupRequest req)
        {
            return await RequestChatClient.PostAPIAsync<Conversation>($"conversation/createGroup", req);
        }

        public async Task<Conversation> CreateChatOneToOne(CreateChatOneToOneRequest req)
        {
            return await RequestChatClient.PostAPIAsync<Conversation>($"conversation/chatOne", req);
        }

        public async Task<MessageDetail> CreateMessage(CreateMessageRequest req)
        {
            return await RequestChatClient.PostAPIAsync<MessageDetail>($"conversation/sendMessage", req);
        }

        public async Task MarkerReadMessage(string conversationId, string userId)
        {
            await RequestChatClient.PutAPIAsync($"conversation/makerReaded/{conversationId}/{userId}");
        }

        public async Task<DeleteConversationResponse> DeleteConversation(string conversationId, string userId)
        {
            return await RequestChatClient.DeleteAPIAsync<DeleteConversationResponse>($"conversation/deleteAllMessage/{conversationId}/{userId}");
        }

        public async Task<DeleteConversationResponse> DeleteMessage(string messageId, string userId)
        {
            return await RequestChatClient.DeleteAPIAsync<DeleteConversationResponse>($"conversation/deleteMessage/{messageId}/{userId}");
        }
        public async Task<PinMessageResponse> PinMessage(string conversationId, string messageId)
        {
            return await RequestChatClient.PutAPIAsync<PinMessageResponse>($"conversation/message/pin/{conversationId}/{messageId}", null);
        }
        public async Task<UnPinMessageResponse> UnpinMessage(string conversationId, string messageId)
        {
            return await RequestChatClient.PutAPIAsync<UnPinMessageResponse>($"conversation/message/unpin/{conversationId}/{messageId}", null);
        }

        public async Task<ChatResponse> PinConversation(string conversationId, string userId)
        {
            return await RequestChatClient.PutAPIAsync<ChatResponse>($"conversation/pinned/{conversationId}/{userId}", null);
        }
        public async Task<ChatResponse>UnPinConversation(string conversationId, string userId)
        {
            return await RequestChatClient.PutAPIAsync<ChatResponse>($"conversation/unpinned/{conversationId}/{userId}", null);
        }

        public async Task<ReactionMessageResponse> ReactionMessage(ReactionMessageRequest req)
        {
            return await RequestChatClient.PutAPIAsync<ReactionMessageResponse>($"conversation/message/reaction", req);
        }

        public async Task<Messages> GetConversationMedia(GetConversationMediaRequest req)
        {
            return await RequestChatClient.GetAPIAsync<Messages>($"conversation/getConversationMedia?conversationId={req.conversationId}&type={req.type}&userId={req.userId}&page={req.page}&limit={req.limit}");
        }

        public async Task<Messages> SearchMessageInConversation(string conversationId, string userId, string keyword, int page = 1, int limit = 10)
        {
            return await RequestChatClient.GetAPIAsync<Messages>($"conversation/findMessage?conversationId={conversationId}&userId={userId}&keyword={keyword}&page={page}&limit={limit}");
        }

        public async Task<Messages> SearchMessageAll(string userId, string keyword, int page = 1, int limit = 10)
        {
            return await RequestChatClient.GetAPIAsync<Messages>($"conversation/findMessageAll?userId={userId}&keyword={keyword}&page={page}&limit={limit}");
        }


        public async Task<UpdateConversationDetailResponse> UpdateGroupInfo(string conversationId, string userId, ConversationInfo req)
        {
            return await RequestChatClient.PutAPIAsync<UpdateConversationDetailResponse>($"conversation/updateInfo/{conversationId}/{userId}", req);
        }

        public async Task<ChatResponse> AddMember(AddMemberReq req)
        {
            return await RequestChatClient.PostAPIAsync<ChatResponse>($"conversation/memeber/add", req);
        }

        public async Task<ChatResponse> RemoveMember(string conversationId, string userId)
        {
            return await RequestChatClient.DeleteAPIAsync<ChatResponse>($"conversation/memeber/remove/{conversationId}/{userId}");
        }

    }
}
