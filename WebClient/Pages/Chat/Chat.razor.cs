using Blazorise;
using Contract.Identity.UserManager;
using Core.Enum;
using Microsoft.JSInterop;
using WebClient.Data.Chats.Conversation;
using Microsoft.AspNetCore.Components;
using Contract.MissonTasks;
using WebClient.Data.Chats.Message;
using WebClient.Exceptions;
using Contract.Projects;

using Color = MudBlazor.Color;
using WebClient.Data.Chats.Groups;
using Newtonsoft.Json;
using Radzen.Blazor;

namespace WebClient.Pages.Chat
{
    public partial class Chat
    {

        public bool IsLoadingDetailMessage { get; set; } = false;
        public string HeaderTitle = "Trò chuyện nội bộ";
        public string ConnectionStatus { get; set; } = "Disconnected";
        public Conversations listConversation { get; set; } = new Conversations();
        public string UserLoginId { get; set; } = string.Empty;
        public IEnumerable<UserIdentityDto> Users = new List<UserIdentityDto>();
        private DotNetObjectReference<Chat> dotNetRef = default!;
        [Inject] IMessageService _messageService { get; set; }
        public Modal CreateTaskModal = default!;
        public List<BasicInfoProjectDto> MyProjects = new List<BasicInfoProjectDto>();

        public string SelectedConversationId { set; get; } = string.Empty;
        public bool ShowConversationDetail = false;
        public bool ShowConversationInfo = false;


        public Messages listMessage { set; get; } = default!;
        public List<MessageDetail> listMessageImageMedia { set; get; } = default!;
        public List<MessageDetail> listMessageDocumentMedia { set; get; } = default!;
        public List<MessageDetail> listMessageLinkMedia { set; get; } = default!;
        public Messages listMessagePinned { set; get; } = default!;
        public List<MessageDetail> listMessageSearch { set; get; } = default!;
        public Messages listMessageSearchAll { set; get; } = new Messages();


        public string SearchQuery = "";
        public bool NotificationEnabled = true;
        public int pageSize { set; get; } = 10;
        public int pageImageMedia { set; get; } = 1;
        public int pageDocumentMedia { set; get; } = 1;
        public int pageLinkMedia { set; get; } = 1;
        public int pageConversation { set; get; } = 1;
        public int pageSizeConversation { set; get; } = 1000;
        public int pageSearchAllMessage { set; get; } = 1;
        public string LastMessageId { set; get; } = string.Empty;
        public string ContentMessageReplyId { set; get; } = string.Empty;
        public string ContentMessageReply { set; get; } = string.Empty;

        public Modal CreateGroupChatModal = default!;
        public Modal CreateChatOneToOneModal = default!;
        public Modal MessagePinnedModal = default!;
        public CreateGroupRequest NewGroupChat { set; get; } = new CreateGroupRequest();
        public CreateChatOneToOneRequest NewChatOneToOne { set; get; } = new CreateChatOneToOneRequest();
        public List<FileSchema> NewFiles { set; get; } = new List<FileSchema>();
        public Conversation ConversationDetail { set; get; } = default!;
        public string SearchMessageAllConversationQuery { set; get; } = string.Empty;
        public string urlChatSocket { set; get; } = string.Empty;
        public string PreviewImageUrl { set; get; } = string.Empty;
        public class ForwardMessageReq
        {
            public Conversation Conversation{set;get;}
            public MessageDetail MessageForward {set;get;}
        }
        protected override async Task OnAfterRenderAsync(bool firstRender)
        {
            if (firstRender)
            {
                await GetAppConfig();
                HeaderTitle = "Trò chuyện nội bộ";
                UserLoginId = (await GetUserIdAsync()).ToString().ToLower();
                dotNetRef = DotNetObjectReference.Create(this);

                await JS.InvokeVoidAsync("connectChat", dotNetRef, urlChatSocket);
                await Task.Delay(500); 
                await JS.InvokeVoidAsync("joinOwnRoom", UserLoginId);
                await JS.InvokeVoidAsync("connectUser", UserLoginId);
                await GetListConversation(pageConversation, pageSizeConversation);
                await GetUsers();
                await GetMyProjects(Guid.Parse(UserLoginId));
                await JS.InvokeVoidAsync("hideLoader");
                StateHasChanged();
            }
        }

        public async Task GetAppConfig()
        {
            var config = await _appConfigService.GetAppliedConfigAsync();
            urlChatSocket = config?.UrlChatSocket;
        }

        public async Task GetUsers()
        {
            Users = await _userManagerService.GetBasicUserInfoAsync();
        }
        public void Dispose()
        {
            JS.InvokeVoidAsync("disConnectChat");
        }


        #region function from js  to call 
        [JSInvokable]
        public async Task ReceiveGroupChatMessage(object data)
        {
            try
            {
                // Kiểm tra dữ liệu đầu vào
                if (data == null)
                {
                    Console.WriteLine("Received null data");
                    return;
                }

                // Giải mã dữ liệu
                MessageDetail message = JsonConvert.DeserializeObject<MessageDetail>(data.ToString());
                if (message == null)
                {
                    Console.WriteLine("Failed to deserialize message");
                    return;
                }
                Console.WriteLine($"DOTNET Received chat message: {data}");
                string roomId = !string.IsNullOrEmpty(message.conversationId) ? message.conversationId : message.roomId;
                message.senderId = !string.IsNullOrEmpty(message.senderId) ? message.senderId : message.userId;
                message.content = !string.IsNullOrEmpty(message.content) ? message.content : message.message;
                listMessage.messages.Add(message);
                if (message.includeLink)
                {
                    message.previewUrlMessage = await GetPreview(message.content);
                }
                var room = listConversation.conversations.FirstOrDefault(x => x._id == roomId);
                if (room != null)
                {
                    room.LastMessage.Content = message.content;
                    StateHasChanged();
                    await Task.Delay(100); // Đợi một chút để đảm bảo DOM đã cập nhật
                    await JS.InvokeVoidAsync("scrollToBottom", "users-chat");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in ReceiveChatMessage: {ex.Message}");
            }
            await Task.CompletedTask;
        }

        [JSInvokable]
        public async Task ReceiveChatMessage(object data)
        {
            try
            {
                // Kiểm tra dữ liệu đầu vào
                if (data == null)
                {
                    Console.WriteLine("Received null data");
                    return;
                }

                // Giải mã dữ liệu
                Conversation message = JsonConvert.DeserializeObject<Conversation>(data.ToString());
                if (message == null)
                {
                    Console.WriteLine("Failed to deserialize message");
                    return;
                }
                LastMessage lastMessage = message.LastMessage;
                var room = listConversation.conversations.FirstOrDefault(x => x._id == lastMessage.ConversationId);

                if (room != null)
                {
                    room.IsNewMessage = true;
                    room.LastMessage.Content = lastMessage.Content;


                    if (lastMessage.SenderId != UserLoginId)
                    {
                        room.UnreadCount++;
                    }

                    StateHasChanged();
                }

            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in ReceiveChatMessage: {ex.Message}");
            }
            await Task.CompletedTask;
        }
        #endregion

    }
}