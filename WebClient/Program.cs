using Blazored.LocalStorage;
using Blazorise;
using Blazorise.Bootstrap;
using Blazorise.Icons.FontAwesome;
using FluentValidation;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.StaticFiles;
using Microsoft.Extensions.FileProviders;
using MudBlazor.Services;
using Radzen;
using Syncfusion.Blazor;
using System.Reflection;
using WebClient;
using WebClient.Data;
using WebClient.Helper;
using WebClient.Identity;
using WebClient.LanguageResources;
using WebClient.RequestHttp;
using WebClient.Service.AppConfigs;
using WebClient.Service.AppHistories;
using WebClient.Service.BloodPressures;
using WebClient.Service.BloodTypes;
using WebClient.Service.BMIs;
using WebClient.Service.Chats;
using WebClient.Service.Companys;
using WebClient.Service.Countrys;
using WebClient.Service.Dashboards;
using WebClient.Service.Departments;
using WebClient.Service.Districts;
using WebClient.Service.DoctorInfos;
using WebClient.Service.DoctorServices;
using WebClient.Service.DoctorWorkHours;
using WebClient.Service.DocumentFiles;
using WebClient.Service.DocumentTypes;
using WebClient.Service.FileFolders;
using WebClient.Service.Firebases;
using WebClient.Service.GlycemicIndexs;
using WebClient.Service.GreetingCards;
using WebClient.Service.ICD10s;
using WebClient.Service.IssuingAgencys;
using WebClient.Service.JS;
using WebClient.Service.MedicalHistories;
using WebClient.Service.MeetingContents;
using WebClient.Service.MissionTasks;
using WebClient.Service.MyFiles;
using WebClient.Service.Notications;
using WebClient.Service.NotificationHistories;
using WebClient.Service.NotificationTemplates;
using WebClient.Service.Patients;
using WebClient.Service.Positions;
using WebClient.Service.PostCategories;
using WebClient.Service.Posts;
using WebClient.Service.Projects;
using WebClient.Service.ProjectTemplates;
using WebClient.Service.Provinces;
using WebClient.Service.QLDH_XML;
using WebClient.Service.QuickBookings;
using WebClient.Service.Roles;
using WebClient.Service.SendingFiles;
using WebClient.Service.Services;
using WebClient.Service.ServiceTypes;
using WebClient.Service.SigningFiles;
using WebClient.Service.Signs.SignatureApprovals;
using WebClient.Service.Signs.SignGroups;
using WebClient.Service.Signs.SignTemplates;
using WebClient.Service.Specialties;
using WebClient.Service.Statistics;
using WebClient.Service.TaskComments;
using WebClient.Service.TaskTemplates;
using WebClient.Service.TemplateSignFiles;
using WebClient.Service.TheKhachHangs;
using WebClient.Service.UnitReviewDetails;
using WebClient.Service.UnitReviews;
using WebClient.Service.Units;
using WebClient.Service.UnitStatistics;
using WebClient.Service.UnitTypes;
using WebClient.Service.Upload;
using WebClient.Service.UserCompanies;
using WebClient.Service.UserReviews;
using WebClient.Service.Users;
using WebClient.Service.Wards;
using WebClient.Service.WebBanners;
using WebClient.Service.WebMenus;
using WebClient.Service.WorkSchedules;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorPages();

builder.Services.AddServerSideBlazor().AddHubOptions(o =>
{
    o.MaximumReceiveMessageSize = 2147483647;
});
builder.Services.AddSyncfusionBlazor();

builder.Services.AddServerSideBlazor();
builder.Services.AddMudServices();

RequestClient.Initialize(builder.Configuration);
RequestChatClient.Initialize(builder.Configuration);
//service
AppSetting.Initialize(builder.Configuration);
builder.Services.AddSingleton<JsonStringLocalizer>();
builder.Services.AddTransient<
    WebClient.Service.Appointments.AppointmentService,
    WebClient.Service.Appointments.AppointmentService
>();
builder.Services.AddTransient<BloodPressureService, BloodPressureService>();
builder.Services.AddTransient<BloodTypeService, BloodTypeService>();
builder.Services.AddTransient<BMIService, BMIService>();
builder.Services.AddTransient<MyFileService, MyFileService>();
builder.Services.AddTransient<CountryService, CountryService>();
builder.Services.AddTransient<CompanyService, CompanyService>();
builder.Services.AddTransient<DashboardService, DashboardService>();
builder.Services.AddSingleton<WeatherForecastService>();
builder.Services.AddScoped<RoleManagerService, RoleManagerService>();
builder.Services.AddTransient<UserManagerService, UserManagerService>();
builder.Services.AddTransient<UnitService, UnitService>();
builder.Services.AddTransient<UnitReviewService, UnitReviewService>();
builder.Services.AddTransient<UnitReviewDetailService, UnitReviewDetailService>();
builder.Services.AddTransient<UnitTypeService, UnitTypeService>();
builder.Services.AddTransient<UploadService, UploadService>();
builder.Services.AddTransient<PositionService, PositionService>();
builder.Services.AddTransient<DepartmentService, DepartmentService>();
builder.Services.AddTransient<DistrictService, DistrictService>();
builder.Services.AddTransient<WardService, WardService>();
builder.Services.AddTransient<FileFolderService, FileFolderService>();
builder.Services.AddTransient<FirebaseService, FirebaseService>();
builder.Services.AddTransient<GlycemicIndexService, GlycemicIndexService>();
builder.Services.AddTransient<ICD10Service, ICD10Service>();
builder.Services.AddTransient<IssuingAgencyService, IssuingAgencyService>();
builder.Services.AddTransient<DocumentTypeService, DocumentTypeService>();
builder.Services.AddTransient<DocumentFileService, DocumentFileService>();
builder.Services.AddTransient<SendingFileService>();
builder.Services.AddTransient<SigningFileService>();
builder.Services.AddTransient<TemplateSignFileService>();
builder.Services.AddTransient<ProjectTemplateService>();
builder.Services.AddTransient<TaskTemplateService>();
builder.Services.AddTransient<ServiceService>();
builder.Services.AddTransient<ServiceTypeService>();
builder.Services.AddTransient<UnitStatisticsService, UnitStatisticsService>();
builder.Services.AddTransient<NotificationnService>();
builder.Services.AddTransient<MeetingContentService>();
builder.Services.AddTransient<WorkScheduleService>();
builder.Services.AddTransient<StatisticsService>();
builder.Services.AddTransient<AppConfigService>();
builder.Services.AddScoped<DownloadFileService>();
builder.Services.AddScoped<TooltipService>();
builder.Services.AddScoped<ClipboardService>();
builder.Services.AddScoped<DialogService>();
builder.Services.AddScoped<NotificationService>();
builder.Services.AddScoped<ProjectService>();
builder.Services.AddTransient<ProvinceService, ProvinceService>();
builder.Services.AddScoped<MissionTaskService>();
builder.Services.AddTransient<CommentService>();
builder.Services.AddScoped<UserReviewService>();
builder.Services.AddTransient<GreetingCardService>();
builder.Services.AddTransient<SpecialtyService>();
builder.Services.AddTransient<DoctorInfoService>();
builder.Services.AddTransient<PostCategoryService>();
builder.Services.AddTransient<WebBannerService>();
builder.Services.AddTransient<WebMenuService>();
builder.Services.AddTransient<JsService>();
builder.Services.AddTransient<PostService>();
builder.Services.AddTransient<MedicalHistoryService>();
builder.Services.AddTransient<DoctorWorkHourService>();
builder.Services.AddTransient<PatientBloodPressureService>();
builder.Services.AddTransient<PatientBMIService>();
builder.Services.AddTransient<PatientGlycemicIndexService>();
builder.Services.AddTransient<NotificationTemplateService>();
builder.Services.AddTransient<NotificationHistoryService>();
builder.Services.AddTransient<PatientService>();
builder.Services.AddTransient<AppHistoryService>();
builder.Services.AddTransient<UserCompanyService>();
builder.Services.AddTransient<XML_CHECKINService>();
builder.Services.AddTransient<XML_TONGHOPService>();
builder.Services.AddTransient<XMLService>();
builder.Services.AddTransient<XML_KQ_KSKService>();
builder.Services.AddTransient<XML_KSKService>();
builder.Services.AddTransient<XML_BNNService>();
builder.Services.AddTransient<XML_DBCLSService>();
builder.Services.AddTransient<XML_DVCLSService>();
builder.Services.AddTransient<XML_DVKTVTYTService>();
builder.Services.AddTransient<XML_THUOCService>();
builder.Services.AddTransient<CardTypeService, CardTypeService>();
builder.Services.AddTransient<CustomerCardService, CustomerCardService>();
builder.Services.AddTransient<CustomerCardDepositService, CustomerCardDepositService>();
builder.Services.AddTransient<CustomerCardPaymentService, CustomerCardPaymentService>();
builder.Services.AddTransient<AttachFileService, AttachFileService>();
builder.Services.AddTransient<ChatService, ChatService>();
builder.Services.AddTransient<DoctorServiceService>();
builder.Services.AddTransient<QuickBookingService>();
builder.Services.AddTransient<SignGroupService>();
builder.Services.AddTransient<SignTemplateService>();
builder.Services.AddTransient<SignTemplateDepartmentService>();
builder.Services.AddTransient<SignTemplateSignerService>();
builder.Services.AddTransient<ApprovalDiscussionService>();
builder.Services.AddTransient<SignatureApprovalService>();
builder.Services.AddTransient<SignatureApprovalSignerService>();
builder.Services.AddTransient<SignatureApprovalReceiverService>();
builder.Services.AddTransient<SignatureApprovalDepartmentService>();
builder.Services.AddTransient<SignatureApprovalAttachService>();
builder.Services.AddBlazoredLocalStorage();
builder.Services.AddAuthorizationCore();
builder.Services.AddScoped<AuthenticationStateProvider, ApiAuthenticationStateProvider>();
// builder.Services.AddScoped<IFcmHelpers, FcmHelpers>();
    // A Socket can be created when needed.
// Here we are creating a socket.io Socket at startup and registering it as a service
// below tells the socket the uri of our socketio-demo-server
// example of listening for a message on a Socket


// FcmSettings fcmSettings = new FcmSettings()
// {
//     SenderId = "80732226122",
//     ServerKey = "AAAAEswEAko:APA91bEiKGWVbJHLMgKp8OkXUdFLP4KfFETSyX-IQ3_12c4fHZRMVJ4DWlITjlAQxT7FHC0lrST9JAHj_onoVQHKLlG8QNym8MBhEyAo9P97kGlh8XKwUVwhUQ__JuuSUbxG6pCqyR-x",
// };
// builder.Services.AddSingleton(fcmSettings);
// builder.Services.AddHttpClient<FcmSender>();
// builder.Services.AddSingleton<IFcmSender, FcmSender>();

//note:
var assembly = Assembly.GetExecutingAssembly();
var types = assembly.GetTypes().Where(t => typeof(IValidator).IsAssignableFrom(t) && t.IsClass);
foreach (var type in types)
{
    builder.Services.AddTransient(type);
}

builder
    .Services.AddBlazorise(options =>
    {
        options.Immediate = true;
    })
    .AddBootstrapProviders()
    .AddFontAwesomeIcons();

builder.Services.AddCors();
var app = builder.Build();
Syncfusion.Licensing.SyncfusionLicenseProvider.RegisterLicense("Ngo9BigBOggjHTQxAR8/V1NHaF5cWWdCf1FpRmJGdld5fUVHYVZUTXxaS00DNHVRdkdnWH5dcHRUQ2hfWE12V0c=");


// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();

var provider = new FileExtensionContentTypeProvider();

// Add new MIME type mappings
provider.Mappings[".res"] = "application/octet-stream";
provider.Mappings[".pexe"] = "application/x-pnacl";
provider.Mappings[".nmf"] = "application/octet-stream";
provider.Mappings[".mem"] = "application/octet-stream";
provider.Mappings[".wasm"] = "application/wasm";
provider.Mappings[".js"] = "application/javascript";  
provider.Mappings[".mjs"] = "application/javascript";
provider.Mappings[".module.js"] = "application/javascript";
app.Use(async (context, next) =>
{
    var path = context.Request.Path.Value;
    if (path != null && (
        path.Contains(".module.js") || 
        path.Contains(".lib.module.js") ||
        path.EndsWith(".js")))
    {
        context.Response.Headers["Content-Type"] = "application/javascript";
    }
    await next();
});

app.UseStaticFiles(); 
app.UseStaticFiles(
    new StaticFileOptions
    {
        FileProvider = new PhysicalFileProvider(
            Path.Combine(Directory.GetCurrentDirectory(), "wwwroot")
        ),
        ContentTypeProvider = provider,
        RequestPath = "/StaticFiles"
    }
);

app.UseCors(policy =>
    policy.AllowAnyMethod().AllowAnyHeader().SetIsOriginAllowed(origin => true).AllowCredentials()
);

app.UseRouting();

// app.MapBlazorHub();
// app.MapFallbackToPage("/_Host");
app.UseEndpoints(endpoints =>
{
    endpoints.MapBlazorHub();
    
    endpoints.MapFallbackToPage("/chat/{*path}", "/_Host.Chat");
    endpoints.MapFallbackToPage("/review/{*path}", "/_Host.Default");
    endpoints.MapFallbackToPage("/{*path}", "/_Host");
});


app.Run();
