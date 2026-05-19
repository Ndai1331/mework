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
using WebClient.Setting;
using Radzen;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.AspNetCore.Components.Web;
using HtmlAgilityPack;
using Core.Helper;


namespace WebClient.Pages.Chat
{
    public partial class Chat
    {
        #region Message

        public void OpenMessagePinnedModal()
        {
            MessagePinnedModal.Show();
            StateHasChanged();
        }


        private void StartNewConversation() => Console.WriteLine("Starting a new conversation...");
        public async Task LoadMoreMessage()
        {
            // Kiểm tra điều kiện null trước khi thao tác
            if (string.IsNullOrEmpty(SelectedConversationId) || string.IsNullOrEmpty(UserLoginId))
            {
                return;
            }

            var result = await _chatService.GetListMessage(SelectedConversationId, UserLoginId, LastMessageId, pageSize);

            if (result?.messages != null && result.messages.Count > 0)
            {
                LastMessageId = result.messages.Last()._id;
                result.messages.Reverse();
                listMessage.messages.InsertRange(0, result.messages);
                // await InvokeAsync(StateHasChanged);
            }
        }

        private async Task LoadMessageById(string messageId)
        {
            await JS.InvokeVoidAsync("showLoader");
            
            if (listMessage.messages != null && listMessage.messages.FirstOrDefault(x => x._id == messageId) != null)
            {
                await JS.InvokeVoidAsync("scrollToUpMessage", messageId);
                return;
            }
            else
            {
                IsLoadingDetailMessage = true;
                //Thực hiện call api get message tới khi xuất hiện message._id == messageId thì dừng
                do
                {
                    await Task.Delay(500);
                    var result = await _chatService.GetListMessage(SelectedConversationId, UserLoginId, LastMessageId, pageSize);
                    if (result.messages != null && result.messages.Count > 0)
                    {
                        LastMessageId = result.messages.Last()._id;
                        result.messages.Reverse();
                        listMessage.messages.InsertRange(0, result.messages);
                        await JS.InvokeVoidAsync("scrollToUpMessageNotShadow", messageId);
                    }
                } while (listMessage.messages != null && listMessage.messages.FirstOrDefault(x => x._id == messageId) == null);

                await Task.Delay(1000);
                IsLoadingDetailMessage = false;
                await JS.InvokeVoidAsync("scrollToUpMessage", messageId);
                await JS.InvokeVoidAsync("hideLoader");

            }
        }

        public async Task SendMessage(string message)
        {

            if (!string.IsNullOrEmpty(message))
            {
                CreateMessageRequest req = new CreateMessageRequest();
                req.conversationId = SelectedConversationId;
                req.senderId = UserLoginId;
                req.content = message;
                req.type = "user";
                req.files = NewFiles != null && NewFiles.Count > 0 ? NewFiles : null;
                req.replyMessageId = !string.IsNullOrEmpty(ContentMessageReplyId) ? ContentMessageReplyId : null;
                req.isPrivate = false;
                var res = await _chatService.CreateMessage(req);
                NewFiles = new List<FileSchema>();
                CancelReplyMessage();
                await JS.InvokeVoidAsync("scrollToBottom", "users-chat");
                StateHasChanged();
            }
        }

        private void ReplyMessage(MessageDetail message)
        {
            ContentMessageReplyId = message._id;
        }



        private void CancelReplyMessage()
        {
            ContentMessageReplyId = string.Empty;
        }


        private async Task ShowConfirmDeleteMessage(MessageDetail message)
        {
            //Show confirm delete message
            if (await _messageService.Confirm(L["Confirmation.Message"], L["Confirmation"]))
            {
                await DeleteMessage(message._id);
            }
        }

        private async Task DeleteMessage(string messageId)
        {
            var res = await _chatService.DeleteMessage(messageId, UserLoginId);
            if (res != null && res.message == "Message deleted")
            {
                listMessage.messages.RemoveAll(x => x._id == messageId);
                // StateHasChanged();
            }
        }

        private async Task UnPinMessage(MessageDetail message)
        {
            var res = await _chatService.UnpinMessage(SelectedConversationId, message._id);
            if (res != null && res.message == "Message unpinned")
            {
                listMessagePinned = await _chatService.GetListMessagePinned(message.conversationId);
            }
        }
        private async Task PinMessage(MessageDetail message)
        {
            var res = await _chatService.PinMessage(message.conversationId, message._id);
            if (res != null && res.message == "Message pinned")
            {
                listMessagePinned = await _chatService.GetListMessagePinned(message.conversationId);
                // await _messageService.Success(L["Success"], "Tin nhắn đã được ghim");
                // StateHasChanged();
            }
            else
            {
                // await _messageService.Error(L["Error"], L["Error"]);
            }
        }

        private async Task ReactToMessage(MessageDetail message)
        {
            ReactionMessageRequest req = new ReactionMessageRequest();
            req.conversationId = message.conversationId;
            req.messageId = message._id;
            req.userId = UserLoginId;
            req.action = ReactionType.Heart.ToString();
            var res = await _chatService.ReactionMessage(req);
            if (res != null && res.message == "Reaction added")
            {
                message.likedBys.Add(new LikedBy
                {
                    userId = UserLoginId,
                    action = ReactionType.Heart.ToString(),
                    _id = message._id
                });
                StateHasChanged();
            }
            else
            {
                await _messageService.Error(L["Error"], L["Error"]);
            }
        }


        async Task OnChooseFiles(InputFileChangeEventArgs args)
        {
            await InvokeAsync(
                async () =>
                {
                    var fileUploads = new List<IBrowserFile>();
                    foreach (var file in args.GetMultipleFiles())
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
                                var fileType = GetFileType(!string.IsNullOrEmpty(fileDto.Extension) ? fileDto.Extension.ToLower() : "");
                                var newFile = new FileSchema
                                {
                                    fileName = fileDto.FileName,
                                    url = fileDto.Url,
                                    fileId = fileDto.Id.ToString(),
                                    type = fileType
                                };
                                NewFiles.Add(newFile);
                            }
                        }

                    }
                    catch (Exception ex)
                    {
                        // await _messageService.Error(L["Error"], $"Client-side file read error: {ex.Message}");
                    }
                },
                ActionType.UploadFile
            );
        }

        private string GetFileType(string extension)
        {
            if (extension.Contains("xml") || extension.Contains("pdf") || extension.Contains("doc") || extension.Contains("docx") || extension.Contains("xls") || extension.Contains("xlsx") || extension.Contains("ppt") || extension.Contains("pptx"))
                return "document";

            if (extension.Contains("jpg") || extension.Contains("jpeg") || extension.Contains("png") || extension.Contains("gif") || extension.Contains("bmp") || extension.Contains("tiff") || extension.Contains("ico") || extension.Contains("webp") || extension.Contains("svg"))
                return "image";

            if (extension.Contains("mp4") || extension.Contains("avi") || extension.Contains("mov") || extension.Contains("wmv") || extension.Contains("flv") || extension.Contains("webm") || extension.Contains("mkv"))
                return "video";

            if (extension.Contains("mp3") || extension.Contains("wav") || extension.Contains("ogg") || extension.Contains("aac") || extension.Contains("flac") || extension.Contains("m4a") || extension.Contains("wma") || extension.Contains("aiff") || extension.Contains("au") || extension.Contains("mid") || extension.Contains("midi") || extension.Contains("ra") || extension.Contains("rm") || extension.Contains("ram") || extension.Contains("wma") || extension.Contains("m3u") || extension.Contains("m3u8") || extension.Contains("pls") || extension.Contains("m3u8"))
                return "audio";

            return "none";
        }

        private string GetFileIcon(string fileName)
        {
            string extension = fileName.Split('.').Last();
            if (extension.Contains("pdf"))
                return "fas fa-file-pdf";
            if (extension.Contains("doc") || extension.Contains("docx"))
                return "fas fa-file-word";
            if (extension.Contains("xls") || extension.Contains("xlsx"))
                return "fas fa-file-excel";
            if (extension.Contains("ppt") || extension.Contains("pptx"))
                return "fas fa-file-powerpoint";
            if (extension.Contains("txt") || extension.Contains("md"))
                return "fas fa-file-alt";
            if (extension.Contains("zip") || extension.Contains("rar") || extension.Contains("7z"))
                return "fas fa-file-archive";
            if (extension.Contains("mp3") || extension.Contains("wav") || extension.Contains("ogg") || extension.Contains("aac") || extension.Contains("flac") || extension.Contains("m4a") || extension.Contains("wma") || extension.Contains("aiff") || extension.Contains("au") || extension.Contains("mid") || extension.Contains("midi") || extension.Contains("ra") || extension.Contains("rm") || extension.Contains("ram") || extension.Contains("wma") || extension.Contains("m3u") || extension.Contains("m3u8") || extension.Contains("pls") || extension.Contains("m3u8"))
                return "fas fa-file-audio";
            return "fas fa-file";
        }

        private void DeleteFiles()
        {
            NewFiles.Clear();
            StateHasChanged();
        }

    
        #endregion

        public async Task<PreviewUrlMessage> GetPreview(string message)
        {
            if (string.IsNullOrEmpty(message))
                return null;

            List<string> urls = GetlistUrlFromMessage(message);
            if (urls.Count == 0)
                return null;
            try
            {
                using var httpClient = new HttpClient();
                var response = await httpClient.GetStringAsync(urls[0]);

                var htmlDoc = new HtmlDocument();
                htmlDoc.LoadHtml(response);

                var title = htmlDoc.DocumentNode.SelectSingleNode("//meta[@property='og:title']")?.GetAttributeValue("content", null)
                            ?? htmlDoc.DocumentNode.SelectSingleNode("//title")?.InnerText;
                var description = htmlDoc.DocumentNode.SelectSingleNode("//meta[@property='og:description']")?.GetAttributeValue("content", null)
                                  ?? htmlDoc.DocumentNode.SelectSingleNode("//description")?.InnerText;
                var image = htmlDoc.DocumentNode.SelectSingleNode("//meta[@property='og:image']")?.GetAttributeValue("content", null)
                            ?? "";
                return new PreviewUrlMessage { title = title, description = description, image = image , weburl = urls[0] };
            }
            catch
            {
                return null;
            }
        }


        private List<string> GetlistUrlFromMessage(string message)
        {
            return System.Text.RegularExpressions.Regex.Matches(message, @"https?://\S+")
                        .Cast<System.Text.RegularExpressions.Match>()
                        .Select(m => m.Value)
                        .ToList();
        }
    }


    public class KeyboardEventData
    {
        public KeyboardEventArgs KeyboardEvent { get; set; }
        public string Message { get; set; }
    }


}