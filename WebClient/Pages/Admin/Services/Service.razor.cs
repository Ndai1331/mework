using System;
using System.Buffers.Text;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using Blazorise;
using Contract;
using Contract.Genders;
using Contract.Provinces;
using Contract.Services;
using Contract.ServiceTypes;
using Contract.Statistics;
using Core.Enum;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.JSInterop;
using Radzen;
using Radzen.Blazor;
using WebClient.Exceptions;
using WebClient.LanguageResources;
using WebClient.Setting;
using static Contract.HttpObject;

namespace WebClient.Pages.Admin.Services
{
    public partial class Service
    {
        public List<ServiceDto> Services = new List<ServiceDto>();
        public CreateUpdateServiceDto NewService = new CreateUpdateServiceDto();
        public CreateUpdateServiceDto EditingService = new CreateUpdateServiceDto();

        public ServiceFilterPagingDto Filter = new ServiceFilterPagingDto();
        public Guid EditServiceId { get; set; }
        [Inject]  IMessageService _messageService { get; set; }

        public string HeaderTitle = "Service";
        public bool IsLoading { get; set; } = true;
        public int DefaultPageSize { set; get; } = 20;
        public int TotalItem { set; get; } = 0;
        public Service()
        {
        }
        protected override async void 
            OnAfterRender(bool firstRender)
        {
            if (firstRender)
            {
               
                await InvokeAsync(async () =>
                {
                    IsLoading = false;
                    HeaderTitle = L["Service"];
                    await GetServices();
                    StateHasChanged();
                }, ActionType.LoadData, false);
            }
        }
     
         public async Task GetServices(LoadDataArgs? args = null)
        {
            IsLoading = true;

            if (args != null)
            {
                DefaultPageSize = args.Top ?? 20;
                Filter.Skip = args.Skip ?? 0;
                Filter.Take = args.Top ?? DefaultPageSize;

                if (args.Filters != null)
                {
                    Filter.FilterText = null;

                    foreach (var filter in args.Filters)
                    {
                        switch (filter.Property)
                        {
                            case "Name":
                                Filter.Name = (string)filter.FilterValue;
                                break;
                            case "Code":
                                Filter.Code = (string)filter.FilterValue;
                                break;
                            case "ServiceTypeCode":
                                Filter.ServiceTypeCode = (string)filter.FilterValue;
                                break;
                        }

                    }
                }
            }
            var result  = await _serviceService.GetListPagingAsync(Filter);
            if (result.IsSuccess)
            {
                Services = result.Data.Items;
                TotalItem = result.Data.TotalItems;
            }
            else
                NotifyMessage(NotificationSeverity.Error, result.Message, 2000);
            IsLoading = false;
        }


        public async Task DeleteService(Guid id)
        {
            var result = await _serviceService.DeleteAsync(id);
            if(result.IsSuccess)
            {
                await GetServices();
                NotifyMessage(NotificationSeverity.Success, "Delete Success", 2000);
            }
            else
            {
                NotifyMessage(NotificationSeverity.Error, result.Message, 2000);
            }
        }

        public async Task ShowConfirmMessage(Guid id)
        {
            if (await _messageService.Confirm(L["Confirmation.Message"], L["Confirmation"]))
            {
                await DeleteService(id);
            }
        }
        async Task GoToEditPage(string? id)
        {
            _navigationManager.NavigateTo($"services/{id}");
        }

        async Task GoToCreatePage()
        {
            _navigationManager.NavigateTo($"services/create");
        }
    }
}