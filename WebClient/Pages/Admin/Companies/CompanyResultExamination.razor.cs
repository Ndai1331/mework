using BlazorDateRangePicker;
using Contract.Identity.UserManager;
using Contract.Posts;
using Contract.QLDH_XML.XML_CHECKINs;
using Contract.Statistics;
using Core.Enum;
using OfficeOpenXml.Table;
using OfficeOpenXml;
using Radzen;
using Microsoft.JSInterop;
using NUglify;
using Contract.DocumentTypes;
using Radzen.Blazor;
using static MudBlazor.CategoryTypes;
using Contract;
using OfficeOpenXml.Style;
using System.Data;
using WebClient.Helper;
using Domain.Identity.UserRoles;
using System.Linq;
using Microsoft.AspNetCore.Components.Web;

namespace WebClient.Pages.Admin.Companies
{
    public partial class CompanyResultExamination
    {
        public string HeaderTitle = "Lịch sử KCB";
        public List<EnumBaseDto> PhanLoaiSucKhoes { get; set; } = new List<EnumBaseDto>();

        public XMLFilterPagingDto Filter = new XMLFilterPagingDto();
        public List<UserDto> Patients = new List<UserDto>();

        public StatisticFilter StatisticFilter { get; set; } = new StatisticFilter();
        public Dictionary<string, DateRange> DateRanges { get; set; } = new Dictionary<string, DateRange>();
        public (DateTimeOffset? StartDay, DateTimeOffset? EndDay) Timeline = (null, null);
        public bool IsLoading { get; set; } = true;
        public int TotalItem { set; get; } = 0;
        public int DefaultPageSize { set; get; } = 20;
        public int? CompanyId { set; get; }

        protected async override Task OnInitializedAsync()
        {
            IsLoading = true;

            var authstate = await GetAuthenticationStateAsync.GetAuthenticationStateAsync();
            var user = authstate.User;

            CompanyId = int.TryParse(user.Claims.FirstOrDefault(x => x.Type.EndsWith("CompanyId"))?.Value ?? string.Empty, out int userCompanyId) ? userCompanyId  : null;

        }

        protected override async Task OnAfterRenderAsync(bool firstRender)
        {
            Filter.Skip = 0;
            Filter.Take = DefaultPageSize;

            if (firstRender)
            {

                await InvokeAsync(async () =>
                {
                    HeaderTitle = L["CompanyResultExamination"];

                    PhanLoaiSucKhoes = Enum.GetValues(typeof(Core.Enum.PhanLoaiSucKhoe)).Cast<Core.Enum.PhanLoaiSucKhoe>().ToArray().Select(s => new EnumBaseDto { Value = (int)s, Text = s.ToString() }).ToList();
                    PhanLoaiSucKhoes.Insert(0, new EnumBaseDto { Text = "Tất cả", Value = 0 });

                    if (CompanyId != null)
                    {
                        (DateRanges, Timeline.StartDay, Timeline.EndDay) = await GetDateRangePickersWithDefault();
                        (StatisticFilter.StartDay, StatisticFilter.EndDay) = GetDateTimeFromOffSet(Timeline.StartDay, Timeline.EndDay);

                        await GetPatients();
                    }

                    StateHasChanged();
                }, ActionType.LoadData, false);

            }
        }
        public async Task OnChangedDate()
        {
            (StatisticFilter.StartDay, StatisticFilter.EndDay) = GetDateTimeFromOffSet(Timeline.StartDay, Timeline.EndDay);
            await GetPatients();
        }

        public async Task GetPatients(LoadDataArgs? args = null)
        {
            IsLoading = true;

            if(args is LoadDataArgs)
            {
                DefaultPageSize = args.Top ?? 20;
                Filter.Skip = args.Skip ?? 0;
                Filter.Take = args.Top ?? DefaultPageSize;

                foreach (var filter in args.Filters)
                {
                    if ("UserCode" == filter.Property)
                    {
                        Filter.MA_BN = (string)filter.FilterValue;
                    }

                    if ("UserExaminationBenhTat" == filter.Property)
                    {
                        Filter.BENH_TAT = (string)filter.FilterValue;
                    }

                    if ("UserExaminationXNNT" == filter.Property)
                    {
                        Filter.XN_NUOC_TIEU = (string)filter.FilterValue;
                    }

                    if ("UserExaminationXNNT" == filter.Property)
                    {
                        Filter.XN_NUOC_TIEU = (string)filter.FilterValue;
                    }
                  
                    if ("UserExaminationXNMAU" == filter.Property)
                    {
                        Filter.XN_MAU = (string)filter.FilterValue;
                    }

                    if ("UserExaminationCDHA_TDCN" == filter.Property)
                    {
                        Filter.CDHA_TDCN = (string)filter.FilterValue;
                    }

                    if ("Gender" == filter.Property)
                    {
                        Filter.GIOI_TINH = (int)filter.FilterValue == (int)Gender.Female ? 2 : (int)filter.FilterValue;
                    }
                    if ("FullName" == filter.Property)
                    {
                        Filter.HO_TEN = (string)filter.FilterValue;
                    }
                }
            }

            //var result = await _patientService.GetListByRoles(model);
            //if (result.IsSuccess)
            //{
            //    TotalItem = result.Data != null  && result.Data .Count > 0 ? result.Data.FirstOrDefault().Count : 0;

            //    if (result.Data.Count > 0)
            //    {
            //        Filter.FilterText = string.Join(",", result.Data.Select(x => string.Format("'{0}'", x.UserCode)));
            //        Filter.FromDate = StatisticFilter.StartDay;
            //        Filter.ToDate = StatisticFilter.EndDay;
            //        var resultKQSKS = await _kqKSKService.GetViewListAsync(Filter);
            //        if (resultKQSKS.IsSuccess)
            //        {
            //            foreach(var item in result.Data)
            //            {
            //                item.xML_RESULT_EXAMINATIONs = resultKQSKS.Data.Where(x=>x.MA_BN == item.UserCode).ToList();
            //            }
            //        }
            //    }

            //}
            //else
            //{
            //    NotifyMessage(NotificationSeverity.Error, result.Message, 4000);
            //}

            //Filter.FilterText = string.Join(",", result.Data.Select(x => string.Format("'{0}'", x.UserCode)));


            Filter.FromDate = StatisticFilter.StartDay;
            Filter.ToDate = StatisticFilter.EndDay;
            Filter.CompanyId = CompanyId;
            var resultKQSKS = await _kqKSKService.GetViewListAsync(Filter);
            if (resultKQSKS.IsSuccess)
            {
                Patients = new List<UserDto>();
                TotalItem = resultKQSKS.TotalItems.HasValue ? resultKQSKS.TotalItems.Value : 0;
                foreach (var item in resultKQSKS.Data)
                {
                    if(!Patients.Any(x=>x.UserCode == item.MA_BN))
                    {
                        Patients.Add(new UserDto()
                        {
                            UserCode = item.MA_BN,
                            FullName = item.HO_TEN,
                            DOBString = resultKQSKS.Data.Where(x => x.MA_BN == item.MA_BN).OrderByDescending(x=>x.NGAY_SINH.Length).FirstOrDefault().NGAY_SINH,
                            Gender = item.GIOI_TINH == 1 ? Gender.Male : Gender.Female,
                            xML_RESULT_EXAMINATIONs = resultKQSKS.Data.Where(x => x.MA_BN == item.MA_BN).ToList()
                        });
                    }
                }
            }

            IsLoading = false;
        }

        public async Task ShowDetailByMALK(string UserCode)
        {
            _navigationManager.NavigateTo($"/company-result-examinations-admins/{UserCode}");
        }


        async Task ExportToExcel()
        {
            try
            {
                IsLoading = true;
                PostFitlerPagingDto filter = new PostFitlerPagingDto()
                {
                    Take = 0
                };
                // Generate Excel content
                ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
                using ExcelPackage pack = new ExcelPackage();
                ExcelWorksheet ws = pack.Workbook.Worksheets.Add(DateTime.Now.ToString("yyyy-MM-dd"));
              
                ws.Cells["A1"].LoadFromCollection(Patients.Select(x=> new
                {
                    MA_NV = x.UserCode,
                    HO_TEN = x.FullName,
                    GIOI_TINH = x.Gender,
                    NAM_SINH = x.DOBString,
                    BMI = x.UserExaminationBMI,
                    CHI_SO = x.UserExaminationChiSo,
                    CDHA_TDCN = x.UserExaminationCDHA_TDCN,
                    XN_MAU = x.UserExaminationXNMAU,
                    XN_NUOC_TIEU = x.UserExaminationXNNT,
                    XN_KHAC = x.UserExaminationXNKHAC,
                    BENH_TAT = x.UserExaminationBenhTat,
                    PHAN_LOAI_SUC_KHOE =  x.UserExaminationShortSumary
                }), true, TableStyles.Light1);

                ExcelRange cells = ws.Cells[2,5, Patients.Count() + 1, 12];
                foreach (var cell in cells)
                {
                    ExportHelper.SetRichTextFromHtml(cell);
                }

                for (int i = 1; i < 13; i++)
                {
                    if(i< 5)
                    {
                        ws.Column(i).Style.VerticalAlignment= ExcelVerticalAlignment.Center;
                        if(i == 2)
                        {
                            ws.Column(i).Width = 25;
                        }
                        else
                        {
                            ws.Column(i).Width = 12;
                        }
                    }
                    else
                    {
                        ws.Column(i).Style.WrapText = true;
                        ws.Column(i).Style.VerticalAlignment= ExcelVerticalAlignment.Top;
                        if (i == 10 || i == 7)
                        {
                            ws.Column(i).Width = 100;
                        }
                        else ws.Column(i).Width = 30;
                    }
                }

                var fileName = $"result.xlsx";
                await JS.InvokeVoidAsync("saveAsFile", fileName, Convert.ToBase64String(pack.GetAsByteArray()));

                IsLoading = false;
            }
            catch
            {
                IsLoading = false;
            }
        }



        public async Task OnChangeSelectedPhanLoaiSucKhoe(object value)
        {
            string objectValue = value != null ? value.ToString() : string.Empty;

            if (objectValue.ToLower() == "tất cả")
            {
                Filter.PHANLOAISUCKHOE = string.Empty;
            }
            else
            {
                Filter.PHANLOAISUCKHOE = objectValue;
            }
            await GetPatients();
        }
        async Task OnEnterKeyPressed(KeyboardEventArgs value)
        {
            if (value.Key == "Enter")
            {
                await GetPatients();
            }
        }
    }
}