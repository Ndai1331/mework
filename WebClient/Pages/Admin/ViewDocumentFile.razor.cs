using System;
using System.Threading.Tasks;
using Contract.DocumentFiles;
using Contract.SendingFiles;
using Core.Enum;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;

namespace WebClient.Pages.Admin
{
    public partial class ViewDocumentFile 
    {
        
        [Parameter]
        [SupplyParameterFromQuery(Name = "fileId")]
        public Guid FileID { get; set; }

        public DocumentFileDto DocumentFile { get; set; } = new DocumentFileDto();
        
        
        public ViewDocumentFile()
        {
            
        }


        protected override async void OnAfterRender(bool firstRender)
        {
            if (firstRender)
            {
                await InvokeAsync(async () =>
                {
                    var roles = await GetUserRolesAsync();
                    if (!(roles.Contains("ADMIN") || roles.Contains("DOCUMENTMANAGER")))
                    {
                        var mySharedfile =  await _sendingFileService.GetAndCheckSharedWithMe(new CheckingSharedWithMeRequestDto()
                        {
                            FileID = FileID,
                            UserID = await GetUserIdAsync()
                        });

                        if (mySharedfile is null)
                        {
                            _navigationManager.NavigateTo("/access",true);
                        }
                    }
                    await GetDocumentFile();
                    StateHasChanged();
                }, ActionType.LoadData, false);
            }
        }

        public async Task GetDocumentFile()
        {
           DocumentFile =  await _documentFileService.GetAsync(FileID);
        }

        async Task DownloadFile(string url,Guid documentFileId)
        {
            DocumentFile.DownloadCount += 1;
         
            await JS.InvokeVoidAsync("downloadURI", url,DateTime.Now.Date.ToString());
            await _documentFileService.UpdateDownloadCountAsync(documentFileId);
            StateHasChanged();
        }
        
        async  Task PrintFile(Guid documentFileId)
        {
            DocumentFile.PrintCount += 1;
            await _documentFileService.UpdatePrintCountAsync(documentFileId);
            await JS.InvokeVoidAsync("printAsFile", "bv-199");
        }
    }
}