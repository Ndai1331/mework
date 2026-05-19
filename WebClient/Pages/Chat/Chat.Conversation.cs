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
using Radzen;
using Microsoft.AspNetCore.Components.Forms;
using WebClient.Setting;

namespace WebClient.Pages.Chat
{
    public partial class Chat
    {

        public Conversation SelectedConversation { get; set; } = default!;
        public Conversations conversationsForwardMessage { get; set; } = default!;
        public Modal SearchConversationModal = default!;
        public int pageConversationForwardMessage = 0;
        public RadzenDataGrid<Conversation> dataGridSearchConversationRef = default!;
        public AddMemberReq AddNewMemberModel {set;get;} =  new AddMemberReq();
        public List<MessageDetail> ListMessagePinnedAllConversation { set; get; } = default!;

        public List<WebClient.Data.Chats.Conversation.Participant> listMember { get; set; } = new List<WebClient.Data.Chats.Conversation.Participant>();

        public Modal UpdateConversationInfoModal = default!;
        public ConversationInfo NewConversationInfo = new ConversationInfo();

        // private void ClosedChip(Guid id)
        // {
        //     NewGroupChat.userIds.Remove(id.ToString());
        // }
        // public void OnMemberChange(object memberId)
        // {
        //     List<Guid> selectedItem = ((IEnumerable<Guid>)memberId).ToList();
        //     NewGroupChat.userIds = selectedItem.Select(id => id.ToString().ToLower()).Distinct().ToList();
        // }

        private async Task AddMemberToConversation()
        {
            if(!string.IsNullOrEmpty(AddNewMemberModel.userId)){
                var res = await _chatService.AddMember(AddNewMemberModel);
                if(res.message == "Settings updated" && res.conversation != null)
                {
                    listMember = res.conversation.Participants;
                    await AddMemberModal.Hide();
                }
            }else{
                await _messageService.Info(L["Info"], "Vui lòng chọn thành viên để thêm vào nhóm");
            }
        }

        private async Task LeftGroup()
        {
            var res = await _chatService.RemoveMember(SelectedConversationId, UserLoginId);
            if(res.message == "Settings updated" && res.conversation != null)
            {
                listMember = res.conversation.Participants;
                await AddMemberModal.Hide();
            }
        }
        private async Task RemoveMemberFromConversation(string removeUserId)
        {
            var res = await _chatService.RemoveMember(SelectedConversationId, removeUserId);
            if(res.message == "Settings updated" && res.conversation != null)
            {
                listMember = res.conversation.Participants;
                await AddMemberModal.Hide();
            }
        }

        private async Task CreateGroupChat()
        {
            var res = await _chatService.CreateGroup(NewGroupChat);
            if (res != null)
            {
                listConversation.conversations.Insert(0, res);
                NewGroupChat = new CreateGroupRequest();
            }
        }

        private async Task CreateChatOneToOne()
        {
            var res = await _chatService.CreateChatOneToOne(NewChatOneToOne);
            if (res != null)
            {
                listConversation.conversations.Insert(0, res);
            }
        }

        private void SearchConversations() => Console.WriteLine($"Searching for: {SearchQuery}");

        public async Task LoadMoreConversation()
        {
            pageConversation++;
            await GetListConversation(pageConversation, pageSizeConversation);
        }

        public async Task GetListConversation(int page, int pageSize)
        {
            var result = await _chatService.GetListConversation(UserLoginId, page, pageSize);
            listConversation.conversations.AddRange(result.conversations);
            StateHasChanged();
        }

        // Click vào hội thoại
        private async Task SelectConversation(Conversation conversation)
        {
            await JS.InvokeVoidAsync("showLoader");

            if(SelectedConversation != null && SelectedConversation._id == conversation._id)
            {
                await JS.InvokeVoidAsync("hideLoader");
                return;
            }
            listMember = conversation.Participants;
            string conversationId = conversation._id;
            SelectedConversation = conversation;
            listMessage = new Messages();
            LastMessageId = null;
            listMessagePinned = new Messages();
            listMessageSearch = new List<MessageDetail>();
            ShowConversationInfo = false;
            if (conversationId != SelectedConversationId && conversationId != UserLoginId)
            {
                await JS.InvokeVoidAsync("leaveRoom", SelectedConversationId);
                SelectedConversationId = conversationId;
                ShowConversationDetail = true; // Bật hiển thị chi tiết

                // reset media detail
                listMessageImageMedia = new List<MessageDetail>();
                listMessageDocumentMedia =new List<MessageDetail>();
                listMessageLinkMedia = new List<MessageDetail>();

                pageImageMedia = 1;
                pageDocumentMedia = 1;
                pageLinkMedia = 1;
                // end reset media detail

                await JS.InvokeVoidAsync("joinRoom", conversationId);
                listMessage = await _chatService.GetListMessage(conversationId, UserLoginId, null, 10);
                listMessagePinned = await _chatService.GetListMessagePinned(conversationId);
                if (listMessage != null && listMessage.messages != null && listMessage.messages.Count > 0)
                {
                    LastMessageId = listMessage.messages.Last()._id;
                    listMessage.messages.Reverse();

                    if (listMessage.messages.Any(x => x.includeLink))
                    {
                        foreach (var message in listMessage.messages.Where(x => x.includeLink))
                        {
                            message.previewUrlMessage = await GetPreview(message.content);
                        }
                    }

                    StateHasChanged();
                }
                ConversationDetail = conversation;

                await Task.Delay(100); // Đợi một chút để đảm bảo DOM đã cập nhật
                await JS.InvokeVoidAsync("scrollToBottom", "users-chat");
                await _chatService.MarkerReadMessage(SelectedConversationId, UserLoginId);
                ConversationDetail.UnreadCount = 0;

                await JS.InvokeVoidAsync("hideLoader");

            }
        }

        private async Task PinConversation(Conversation conversation)
        {
            var res = await _chatService.PinConversation(conversation._id, UserLoginId);
            if (res != null && res.message == "Conversation pinned")
            {
                conversation.PinnedBys.Add(UserLoginId);
            }
        }

        private async Task UnPinConversation(Conversation conversation)
        {
            var res = await _chatService.UnPinConversation(conversation._id, UserLoginId);
            if (res != null && res.message == "Conversation unpinned")
            {
                conversation.PinnedBys.Remove(UserLoginId);
            }
        }

        public async Task ShowConfirmDeleteConversation(string conversationId)
        {
            if (await _messageService.Confirm(L["Confirmation.Message"], L["Confirmation"]))
            {
                await DeleteConversation(conversationId);
            }
        }

        public async Task ShowConfirmDeleteConversationOnMemberModal(string conversationId)
        {
            if (await _messageService.Confirm(L["Confirmation.Message"], L["Confirmation"]))
            {
                await DeleteConversation(conversationId);
            }

            await MemberModal.Hide();
        }

        private async Task DeleteConversation(string conversationId)
        {
            var res = await _chatService.DeleteConversation(conversationId, UserLoginId);
            if (res != null && res.message == "Messages deleted")
            {
                await JS.InvokeVoidAsync("leaveRoom", conversationId);
                ShowConversationDetail = false;
                SelectedConversationId = string.Empty;
                SelectedConversation = default!;
                ShowConversationInfo = false;
                listConversation.conversations.RemoveAll(x => x._id == conversationId);
                listMember = new List<WebClient.Data.Chats.Conversation.Participant>();
                StateHasChanged();
            }
        }


        public void ShowAllConversation()
        {
            listMessageSearchAll.messages = new List<MessageDetail>();
            pageSearchAllMessage = 1;
            SearchMessageAllConversationQuery = string.Empty;
            StateHasChanged();
        }
        public async Task SearchMoreMessageAllConversation()
        {
            pageSearchAllMessage += 1;
            await SearchMessageAllConversation(false);
        }

        public async Task SearchMessageAllConversation(bool clearData = true)
        {
            if (clearData)
            {
                listMessageSearchAll.messages = new List<MessageDetail>();
                pageSearchAllMessage = 1;
            }
            var res = await _chatService.SearchMessageAll(UserLoginId, SearchMessageAllConversationQuery, pageSearchAllMessage, 10);
            if (res != null && res.messages != null && res.messages.Count > 0)
            {
                listMessageSearchAll.messages.AddRange(res.messages);
            }
            else
            {
                await _messageService.Info(L["Info"], "Không tìm thấy tin nhắn");
            }
            StateHasChanged();
        }

        public async Task SearchMessageInConversation(string message)
        {
            listMessageSearch = new List<MessageDetail>();
            var res = await _chatService.SearchMessageInConversation(SelectedConversationId, 
            UserLoginId, message, 1, 50);
            if (res != null && res.messages != null && res.messages.Count > 0)
            {
                listMessageSearch.AddRange(res.messages);
            }
        }

        private async Task ForwardMessageToConversations(ForwardMessageReq req )
        {
            if (req != null && req.Conversation != null && req.MessageForward != null)
            {
                var reqHttp = new CreateMessageRequest
                {
                    conversationId = req.Conversation._id,
                    senderId = UserLoginId,
                    content = req.MessageForward.content,
                    type = req.MessageForward.type,
                    files = req.MessageForward.files,
                };
                await _chatService.CreateMessage(reqHttp);
            }
            else
            {
                // await _messageService.Info(L["Info"], "Vui lòng chọn hội thoại");
            }
        }


        public async Task ShowUpdateConversationInfoModal()
        {
            NewConversationInfo = ConversationDetail.Info;
            await UpdateConversationInfoModal.Show();
        }

        async Task OnUploadAvatar(UploadChangeEventArgs args)
        {
            await InvokeAsync(
                async () =>
                {
                    var fileUploads = new List<IBrowserFile>();
                    foreach (var file in args.Files)
                    {
                        if (file.Size > BlazorSetting.Document_FILE_LENGTH_LIMIT)
                            throw new FailedOperation(@L["FileSoBig"]);
                        else fileUploads.Add(file);
                    }

                    try
                    {
                        var files = await _uploadService.UploadAnyFiles(fileUploads);
                        if (files != null)
                        {
                            foreach (var fileDto in files)
                            {
                                NewConversationInfo.avatar = new Avatar
                                {
                                    url = fileDto.Url,
                                };
                            }
                        }

                    }
                    catch (Exception ex)
                    {
                        await _messageService.Error(L["Error"], $"Client-side file read error: {ex.Message}");
                    }
                },
                ActionType.UploadFile
            );
        }
        private async Task UpdateConversationInfo()
        {
            var res = await _chatService.UpdateGroupInfo(SelectedConversationId, UserLoginId, NewConversationInfo);
            if (res != null && res.data != null && res.message == "Info updated")
            {
                ConversationDetail.Info = res.data.Info;
                await _messageService.Success(L["Success"], "Cập nhật thông tin nhóm thành công");
                NewConversationInfo = new ConversationInfo();
                await UpdateConversationInfoModal.Hide();
                StateHasChanged();
            }
            else
            {
                await _messageService.Error(L["Error"], "Cập nhật thông tin nhóm thất bại");
            }
        }
    }
}

