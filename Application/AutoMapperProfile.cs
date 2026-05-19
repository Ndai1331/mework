using AutoMapper;
using Contract.AppConfigs;
using Contract.AppHistories;
using Contract.Appointments;
using Contract.BloodPressures;
using Contract.BloodTypes;
using Contract.BMIs;
using Contract.Comments;
using Contract.Companies;
using Contract.Countrys;
using Contract.Departments;
using Contract.Districts;
using Contract.DoctorInfos;
using Contract.DoctorServices;
using Contract.DoctorSpecialties;
using Contract.DoctorWorkHours;
using Contract.DocumentFiles;
using Contract.DocumentTypes;
using Contract.FileFolders;
using Contract.Files;
using Contract.GlycemicIndexs;
using Contract.ICD10s;
using Contract.Identity.RoleManager;
using Contract.Identity.UserManager;
using Contract.IssuingAgencys;
using Contract.MedicalHistories;
using Contract.MeetingContents;
using Contract.MissonTasks;
using Contract.MyFiles;
using Contract.NotificationHistories;
using Contract.Notifications;
using Contract.NotificationTemplates;
using Contract.Patients.PatientBloodPressures;
using Contract.Patients.PatientBMIs;
using Contract.Patients.PatientGlycemicIndexs;
using Contract.Positions;
using Contract.PostCategories;
using Contract.Posts;
using Contract.ProjectMembers;
using Contract.Projects;
using Contract.ProjectTemplates;
using Contract.Provinces;
using Contract.PushNotifications;
using Contract.QLDH_XML.XML_BNNs;
using Contract.QLDH_XML.XML_CHECKINs;
using Contract.QLDH_XML.XML_DBCLSs;
using Contract.QLDH_XML.XML_DVCLSs;
using Contract.QLDH_XML.XML_DVKTVTYTs;
using Contract.QLDH_XML.XML_KQ_KSKs;
using Contract.QLDH_XML.XML_KSKs;
using Contract.QLDH_XML.XML_TONGHOPs;
using Contract.QuickBookings;
using Contract.SendingFiles;
using Contract.Services;
using Contract.ServiceTypes;
using Contract.SigningFiles;
using Contract.Signs.SignatureApprovals;
using Contract.Signs.SignGroups;
using Contract.Signs.SignTemplates;
using Contract.Specialties;
using Contract.TaskTemplates;
using Contract.TemplateSignFiles;
using Contract.TheKhachHang;
using Contract.UnitReviewDetails;
using Contract.UnitReviews;
using Contract.Units;
using Contract.UnitTypes;
using Contract.UserReviews;
using Contract.UserTemplateSignFiles;
using Contract.VNPays;
using Contract.Wards;
using Contract.WebBanners;
using Contract.WebMenus;
using Contract.WorkSchedules;
using Core.Extension;
using Core.Helper;
using Domain.AppConfigs;
using Domain.AppHistories;
using Domain.Appointments;
using Domain.BloodPressures;
using Domain.BloodTypes;
using Domain.BMIs;
using Domain.Comments;
using Domain.Companies;
using Domain.Countrys;
using Domain.Departments;
using Domain.Districts;
using Domain.DoctorInfos;
using Domain.DoctorServices;
using Domain.DoctorSpecialties;
using Domain.DoctorWorkHours;
using Domain.DocumentFiles;
using Domain.DocumentTypes;
using Domain.FileFolders;
using Domain.GlycemicIndexs;
using Domain.GreetingCards;
using Domain.ICD10s;
using Domain.Identity.Roles;
using Domain.Identity.Users;
using Domain.IssuingAgencys;
using Domain.MedicalHistories;
using Domain.MeetingContents;
using Domain.MissionTasks;
using Domain.MyFiles;
using Domain.Notifications;
using Domain.NotificationsHistories;
using Domain.NotificationTemplates;
using Domain.Patients;
using Domain.Positions;
using Domain.PostCategories;
using Domain.Posts;
using Domain.ProjectMembers;
using Domain.Projects;
using Domain.ProjectTemplates;
using Domain.Provinces;
using Domain.PushNotifications;
using Domain.QLDH_Entities;
using Domain.QuickBookings;
using Domain.SendingFiles;
using Domain.Services;
using Domain.ServiceTypes;
using Domain.SigningFiles;
using Domain.Signs.SignatureApprovals;
using Domain.Signs.SignGroups;
using Domain.Signs.SignTemplates;
using Domain.Specialties;
using Domain.StaticFiles;
using Domain.TaskTemplates;
using Domain.TemplateSignFiles;
using Domain.TheKhacHang;
using Domain.UnitReviewDetails;
using Domain.UnitReviews;
using Domain.Units;
using Domain.UnitTypes;
using Domain.UserReviews;
using Domain.UserTemplateSignFiles;
using Domain.VNPays;
using Domain.Wards;
using Domain.WebBanners;
using Domain.WebMenus;
using Domain.WorkSchedules;

namespace Application
{
    public class AutoMapperProfile : Profile
    {
        public AutoMapperProfile()
        {
            CreateMap<TablePushNotificationDto, PushNotification>()
                .ForMember(dest => dest.Roles, opt => opt.Ignore())
                .ForMember(dest => dest.Users, opt => opt.Ignore())
                .ForMember(dest => dest.Departments, opt => opt.Ignore());

            CreateMap<ProjectTemplateRequest, ProjectTemplate>().ReverseMap();
            CreateMap<ProjectTemplate, ProjectTemplateDto>()
                .ForMember(
                    dest => dest.CreatedByFullName,
                    opt =>
                        opt.MapFrom(src =>
                            src.CreatedByUser != null
                                ? (
                                    src.CreatedByUser.FirstName + " " + src.CreatedByUser.LastName
                                ).Trim()
                                : ""
                        )
                );
            CreateMap<ProjectTemplateDto, ProjectTemplate>();

            CreateMap<TaskTemplateRequest, TaskTemplate>().ReverseMap();
            CreateMap<TaskTemplate, TaskTemplateDto>().ReverseMap();

            CreateMap<TemplateSignFileRequest, TemplateSignFile>()
                .ForMember(dest => dest.Code, opt => opt.MapFrom(src => src.Code))
                .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Name))
                .ForMember(dest => dest.UrlFile, opt => opt.MapFrom(src => src.UrlFile))
                .ForMember(dest => dest.CreatedBy, opt => opt.MapFrom(src => src.CreateBy))
                .ForMember(dest => dest.UserTemplateSignFiles, opt => opt.Ignore());

            CreateMap<TemplateSignFileDto, TemplateSignFile>();
            CreateMap<TemplateSignFile, TemplateSignFileDto>()
                .ForMember(
                    dest => dest.CreatedByFullName,
                    opt =>
                        opt.MapFrom(src =>
                            src.CreatedUser != null
                                ? (
                                    src.CreatedUser.FirstName + " " + src.CreatedUser.LastName
                                ).Trim()
                                : ""
                        )
                );
            CreateMap<UserTemplateSignFile, UserTemplateSignFileDto>()
                .ForMember(
                    dest => dest.SignUserFullName,
                    opt =>
                        opt.MapFrom(src =>
                            src.SignUser != null
                                ? (src.SignUser.FirstName + " " + src.SignUser.LastName).Trim()
                                : ""
                        )
                )
                .ForMember(dest => dest.XValue, opt => opt.MapFrom(src => src.X.ToString()))
                .ForMember(dest => dest.YValue, opt => opt.MapFrom(src => src.Y.ToString()));

            CreateMap<UserTemplateSignFileDto, UserTemplateSignFile>();

            CreateMap<AppConfig, AppConfigDto>();
            CreateMap<CreateUpdateAppConfigDto, AppConfig>();
            CreateMap<AppConfig, AppConfigDto>()
                .ForMember(dest => dest.IconURL, opt => opt.MapFrom(src => src.IconFile.URL))
                .ForMember(dest => dest.LogoURL, opt => opt.MapFrom(src => src.LogoFile.URL));

            CreateMap<AppointmentDto, Appointment>().ReverseMap();
            CreateMap<AppointmentServiceDto, Domain.AppointmentServices.AppointmentService>()
                .ReverseMap();
            CreateMap<AppointmentPaymentDto, Domain.AppointmentPayments.AppointmentPayment>()
                .ReverseMap();

            CreateMap<CreateAppointmentDto, Appointment>().ReverseMap();

            CreateMap<AppHistoryDto, AppHistory>();
            CreateMap<AppHistory, AppHistoryDto>()
                .ForMember(
                    dest => dest.FullName,
                    opt => opt.MapFrom(src => (src.User.FirstName + " " + src.User.LastName).Trim())
                );
            CreateMap<CreateUpdateAppHistoryDto, AppHistory>().ReverseMap();

            CreateMap<BloodPressureDto, BloodPressure>().ReverseMap();
            CreateMap<CreateUpdateBloodPressureDto, BloodPressure>().ReverseMap();

            CreateMap<BloodTypeDto, BloodType>().ReverseMap();
            CreateMap<CreateUpdateBloodTypeDto, BloodType>().ReverseMap();

            CreateMap<BMIDto, BMI>().ReverseMap();
            CreateMap<CreateUpdateBMIDto, BMI>().ReverseMap();

            CreateMap<CountryDto, Country>().ReverseMap();
            CreateMap<CreateUpdateCountryDto, Country>().ReverseMap();

            CreateMap<CompanyDto, Company>().ReverseMap();
            CreateMap<CreateUpdateCompanyDto, Company>().ReverseMap();

            CreateMap<ProvinceDto, Province>().ReverseMap();
            CreateMap<CreateUpdateProvinceDto, Province>().ReverseMap();

            CreateMap<DistrictDto, District>()
                .AfterMap(
                    (dto, entity) =>
                    {
                        dto.ProvinceName = entity.Province.Name;
                        dto.ProvinceCode = entity.Province.Code;
                        dto.ProvinceId = entity.Id;
                    }
                )
                .ReverseMap();

            CreateMap<CreateUpdateDistrictDto, District>().ReverseMap();

            CreateMap<WardDto, Ward>()
                .AfterMap(
                    (dto, entity) =>
                    {
                        dto.DistrictName = entity.District.Name;
                        dto.DistrictCode = entity.District.Code;
                        dto.DistrictId = entity.Id;
                    }
                )
                .ReverseMap();

            CreateMap<CreateUpdateWardDto, Ward>().ReverseMap();

            CreateMap<UserWithNavigationProperties, UserWithNavigationPropertiesDto>().ReverseMap();
            CreateMap<CreateUserDto, User>().ReverseMap();
            CreateMap<UpdateUserDto, User>().ReverseMap();
            CreateMap<UpdateUserProfileRequestDto, User>().ReverseMap();
            CreateMap<CreateUpdateUseDto, CreateUserDto>();
            CreateMap<CreateUpdateUseDto, UpdateUserDto>();
            CreateMap<User, UserDto>()
                .ForMember(
                    dest => dest.FullName,
                    opt => opt.MapFrom(src => $"{src.LastName} {src.FirstName}")
                );
            CreateMap<User, UserIdentityDto>()
                .ForMember(
                    dest => dest.FullName,
                    opt => opt.MapFrom(src => $"{src.LastName} {src.FirstName}")
                );
            CreateMap<CreateUpdateUseDto, User>().ReverseMap();
            CreateMap<Role, RoleDto>().ReverseMap();
            CreateMap<RoleDto, CreateUpdateRoleDto>().ReverseMap();
            CreateMap<Role, CreateUpdateRoleDto>().ReverseMap();

            CreateMap<Unit, CreateUpdateUnitDto>().ReverseMap();
            CreateMap<Unit, UnitDto>().ReverseMap();
            CreateMap<CreateUpdateUnitDto, UnitDto>().ReverseMap();
            CreateMap<UnitWithNavProperties, UnitWithNavPropertiesDto>().ReverseMap();

            CreateMap<
                (Unit Unit, IEnumerable<UnitReviewDetail> UnitReviewDetails),
                (UnitDto Unit, IEnumerable<UnitReviewDetailDto> UnitReviewDetails)
            >()
                .ReverseMap();

            CreateMap<CreateUpdateUnitReviewDto, UnitReview>().ReverseMap();
            CreateMap<UnitReview, UnitReviewDto>().ReverseMap();
            CreateMap<UnitReviewDetailDto, UnitReviewDetail>().ReverseMap();
            CreateMap<CreateUpdateUnitReviewDetailDto, UnitReviewDetail>().ReverseMap();

            CreateMap<CreateUpdateUnitTypeDto, UnitTypeDto>().ReverseMap();
            CreateMap<UnitType, UnitTypeDto>().ReverseMap();
            CreateMap<CreateUpdateUnitTypeDto, UnitType>().ReverseMap();

            CreateMap<Position, PositionDto>().ReverseMap();
            CreateMap<CreateUpdatePositionDto, Position>().ReverseMap();

            CreateMap<Department, DepartmentDto>().ReverseMap();
            CreateMap<CreateUpdateDepartmentDto, Department>().ReverseMap();

            CreateMap<FileFolder, FileFolderDto>().ReverseMap();
            CreateMap<CreateUpdateFileFolderDto, FileFolder>().ReverseMap();

            CreateMap<DocumentType, DocumentTypeDto>().ReverseMap();
            CreateMap<CreateUpdateDocumentTypeDto, DocumentType>().ReverseMap();

            CreateMap<IssuingAgency, IssuingAgencyDto>().ReverseMap();
            CreateMap<CreateUpdateIssuingAgencyDto, IssuingAgency>().ReverseMap();

            CreateMap<DocumentFile, DocumentFileDto>().ReverseMap();
            CreateMap<CreateUpdateDocumentFileDto, DocumentFile>().ReverseMap();

            CreateMap<DocumentFileWithNavProperties, DocumentFileWithNavPropertiesDto>()
                .ReverseMap();

            CreateMap<CreateUpdateMyFileDto, DocumentFile>().ReverseMap();
            CreateMap<MyFile, MyFileDto>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
                .ForMember(
                    dest => dest.DocumentFileId,
                    opt => opt.MapFrom(src => src.DocumentFileId)
                )
                .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.DocumentFile.Name))
                .ForMember(
                    dest => dest.PublicationDate,
                    opt => opt.MapFrom(src => src.DocumentFile.PublicationDate)
                )
                .ForMember(
                    dest => dest.CreationDate,
                    opt => opt.MapFrom(src => src.DocumentFile.CreationDate)
                )
                .ForMember(dest => dest.Note, opt => opt.MapFrom(src => src.DocumentFile.Note))
                .ForMember(
                    dest => dest.StorageCode,
                    opt => opt.MapFrom(src => src.DocumentFile.StorageCode)
                )
                .ForMember(
                    dest => dest.AllowDownloadAndPrint,
                    opt => opt.MapFrom(src => src.DocumentFile.AllowDownloadAndPrint)
                )
                .ForMember(
                    dest => dest.IsDeleted,
                    opt => opt.MapFrom(src => src.DocumentFile.IsDeleted)
                )
                .ForMember(dest => dest.Views, opt => opt.MapFrom(src => src.DocumentFile.Views))
                .ForMember(
                    dest => dest.DownloadCount,
                    opt => opt.MapFrom(src => src.DocumentFile.DownloadCount)
                )
                .ForMember(
                    dest => dest.PrintCount,
                    opt => opt.MapFrom(src => src.DocumentFile.PrintCount)
                )
                .ForMember(dest => dest.FileName, opt => opt.MapFrom(src => src.DocumentFile.Name))
                .ForMember(
                    dest => dest.Extentions,
                    opt => opt.MapFrom(src => src.DocumentFile.Extentions)
                )
                .ForMember(
                    dest => dest.AbsolutePath,
                    opt => opt.MapFrom(src => src.DocumentFile.AbsolutePath)
                )
                .ForMember(dest => dest.URL, opt => opt.MapFrom(src => src.DocumentFile.URL))
                .ForMember(
                    dest => dest.IssuingAgencyId,
                    opt => opt.MapFrom(src => src.DocumentFile.IssuingAgencyId)
                )
                .ForMember(
                    dest => dest.DocumentTypeId,
                    opt => opt.MapFrom(src => src.DocumentFile.DocumentTypeId)
                )
                .ForMember(
                    dest => dest.DocumentFolderId,
                    opt => opt.MapFrom(src => src.DocumentFile.DocumentFolderId)
                )
                .ForMember(
                    dest => dest.CreatedBy,
                    opt => opt.MapFrom(src => src.DocumentFile.CreatedBy)
                );
            //.ForMember(dest => dest.StaticFileId, opt => opt.MapFrom(src => src.DocumentFile.StaticFileId));

            CreateMap<MyFileWithNavProperties, MyFileWithNavPropertiesDto>()
                .ReverseMap();

            CreateMap<CreateUpdateSendingFileDto, SendingFile>().ReverseMap();
            CreateMap<SendingFile, SendingFileDto>().ReverseMap();
            CreateMap<SigningFile, SigningFileDto>().ReverseMap();

            CreateMap<ServiceTypeDto, ServiceType>();
            CreateMap<ServiceType, ServiceTypeDto>()
                .ForMember(dest => dest.ImageUrl, opt => opt.MapFrom(src => src.ImageFile.URL))
                .ForMember(dest => dest.Slug, opt => opt.MapFrom(src => src.Name.GenerateSlug()));

            CreateMap<ServiceDto, Service>();
            CreateMap<Service, ServiceDto>()
                .ForMember(
                    dest => dest.ServiceTypeCode,
                    opt => opt.MapFrom(src => src.ServiceType.Code)
                )
                .ForMember(
                    dest => dest.ServiceTypeName,
                    opt => opt.MapFrom(src => src.ServiceType.Name)
                )
                .ForMember(dest => dest.ImageUrl, opt => opt.MapFrom(src => src.ImageFile.URL));
            CreateMap<CreateUpdateServiceDto, Service>().ReverseMap();

            CreateMap<CreateUpdateServiceTypeDto, ServiceType>().ReverseMap();

            CreateMap<CreateNotificationDto, Notification>().ReverseMap();
            CreateMap<UpdateNotification, Notification>().ReverseMap();
            CreateMap<Notification, NotificationDto>().ReverseMap();

            CreateMap<CreateUpdateWorkScheduleDto, WorkSchedule>().ReverseMap();
            CreateMap<WorkSchedule, WorkScheduleDto>().ReverseMap();
            CreateMap<CreateUpdateMeetingContentDto, MeetingContent>().ReverseMap();
            CreateMap<MeetingContent, MeetingContentDto>().ReverseMap();

            CreateMap<FileModel, StaticFile>();

            CreateMap<GlycemicIndexDto, GlycemicIndex>().ReverseMap();
            CreateMap<CreateUpdateGlycemicIndexDto, GlycemicIndex>().ReverseMap();

            CreateMap<StaticFile, StaticFileDto>();
            CreateMap<CreateUpdateProjectDto, Project>().ReverseMap();
            CreateMap<ProjectMember, ProjectMemberDto>().ReverseMap();

            CreateMap<ProjectMember, ProjectMemberDto>()
              .ForMember(
                  dest => dest.FullName,
                  opt =>
                      opt.MapFrom(src =>
                          (src.User.FirstName + " " + src.User.LastName).Trim()
                      )
              )
              .ForMember(dest => dest.PhoneNumber, opt => opt.MapFrom(src => src.User.PhoneNumber))
              .ForMember(dest => dest.AvatarURL, opt => opt.MapFrom(src => src.User.AvatarURL))
              .ForMember(dest => dest.UserCode, opt => opt.MapFrom(src => src.User.UserCode));

            CreateMap<Project, ProjectDto>();
            CreateMap<Project, CreateUpdateProjectDto>().ReverseMap();
            CreateMap<UserIdentity, UserIdentityDto>().ReverseMap();
            CreateMap<ProjectWithStatistics, ProjectWithStatisticsDto>().ReverseMap();

            CreateMap<MissionTask, MissionTaskDto>().ReverseMap();
            CreateMap<CreateMissionTaskDto, MissionTask>().ReverseMap();
            CreateMap<MissionTask, CreateMissionTaskDto>().ReverseMap();
            CreateMap<MissionTaskWithNavProperties, MissionTaskWithNavPropertiesDto>().ReverseMap();
            CreateMap<CommentWithNavProperties, CommentWithNavPropertiesDto>();
            CreateMap<CreateUpdateCommentDto, Comment>();
            CreateMap<Comment, CommentDto>();
            CreateMap<CreateMissionTaskDto, MissionTask>();
            CreateMap<UpdateMissionTaskDto, MissionTask>();
            CreateMap<MissionTask, MissionTask>();

            CreateMap<MissionTask, MissionTask>();
            CreateMap<GreetingCard, GreetingCard>();

            CreateMap<ICD10Dto, ICD10>().ReverseMap();
            CreateMap<CreateUpdateICD10Dto, ICD10>().ReverseMap();

            CreateMap<CreateUpdateStaticFileDto, StaticFile>();
            CreateMap<UserReviewDto, UserReview>();
            CreateMap<UserReview, UserReviewDto>().
            ForMember(
                dest => dest.UserFullName,
                opt => opt.MapFrom(src => src.ReviewedPerson != null ?
                    (src.ReviewedPerson.LastName + " " + src.ReviewedPerson.FirstName).Trim() : string.Empty)
            );
            CreateMap<CreateUpdateUserReviewDto, UserReview>().ReverseMap();
            CreateMap<UserReviewWithNavigationProperties, UserReviewWithNavigationPropertiesDto>();

            CreateMap<SpecialtyDto, Specialty>();
            CreateMap<Specialty, SpecialtyDto>()
                .ForMember(dest => dest.ImageUrl, opt => opt.MapFrom(src => src.ImageFile.URL));
            CreateMap<CreateUpdateSpecialtyDto, Specialty>().ReverseMap();

            CreateMap<DoctorInfoDto, DoctorInfo>();
            CreateMap<DoctorInfo, DoctorInfoDto>()
                .ForMember(
                    dest => dest.DoctorName,
                    opt =>
                        opt.MapFrom(src =>
                            src.Doctor != null
                                ? (src.Doctor.FirstName + " " + src.Doctor.LastName).Trim()
                                : string.Empty
                        )
                )
                .ForMember(
                    dest => dest.Slug,
                    opt =>
                        opt.MapFrom(src =>
                            src.Doctor != null
                                ? (src.Doctor.FirstName + " " + src.Doctor.LastName).GenerateSlug()
                                : string.Empty
                        )
                )
                .ForMember(dest => dest.ImageUrl, opt => opt.MapFrom(src => src.ImageFile.URL));

            CreateMap<CreateUpdateDoctorInfoDto, DoctorInfo>().ReverseMap();
            CreateMap<DoctorInfo, DoctorInfoDto>()
                .ForMember(dest => dest.DoctorName, opt => opt.MapFrom(src => src.Doctor.FirstName + " " + src.Doctor.LastName));
            CreateMap<DoctorInfoDto, DoctorInfo>();

            CreateMap<DoctorInfoWithNavigation, DoctorInfoWithNavigationDto>().ReverseMap();

            CreateMap<DoctorSpecialtyDto, DoctorSpecialty>();
            CreateMap<DoctorSpecialty, DoctorSpecialtyDto>()
                .ForMember(
                    dest => dest.DoctorName,
                    opt =>
                        opt.MapFrom(src =>
                            (src.Doctor.FirstName + " " + src.Doctor.LastName).Trim()
                        )
                )
                .ForMember(
                    dest => dest.SpecialtyName,
                    opt => opt.MapFrom(src => src.Specialty.Name)
                );
            CreateMap<CreateUpdateDoctorSpecialtyDto, DoctorSpecialty>().ReverseMap();

            CreateMap<DoctorServiceDto, DoctorService>();
            CreateMap<DoctorService, DoctorServiceDto>()
                .ForMember(
                    dest => dest.DoctorName,
                    opt =>
                        opt.MapFrom(src =>
                            (src.Doctor.FirstName + " " + src.Doctor.LastName).Trim()
                        )
                )
                .ForMember(dest => dest.ServiceName, opt => opt.MapFrom(src => src.Service.Name));
            CreateMap<CreateUpdateDoctorServiceDto, DoctorService>().ReverseMap();

            CreateMap<WebBannerDto, WebBanner>().ReverseMap();
            CreateMap<CreateUpdateWebBannerDto, WebBanner>().ReverseMap();

            CreateMap<WebMenuDto, WebMenu>().ReverseMap();

            CreateMap<WebMenuDto, WebMenu>();
            CreateMap<WebMenu, WebMenuDto>()
                .ForMember(dest => dest.ImageUrl, opt => opt.MapFrom(src => src.Image.URL));

            CreateMap<CreateUpdateWebMenuDto, WebMenu>().ReverseMap();

            CreateMap<PostCategoryDto, PostCategory>();
            CreateMap<PostCategory, PostCategoryDto>()
                .ForMember(dest => dest.ImageUrl, opt => opt.MapFrom(src => src.Image.URL));
            CreateMap<CreateUpdatePostCategoryDto, PostCategory>().ReverseMap();

            CreateMap<PostDto, Post>();
            CreateMap<Post, PostDto>()
                .ForMember(
                    dest => dest.PostCategoryName,
                    opt => opt.MapFrom(src => (src.PostCategory.Name).Trim())
                )
                .ForMember(
                    dest => dest.PosterFullName,
                    opt =>
                        opt.MapFrom(src =>
                            src.CreatedUser != null
                                ? (
                                    src.CreatedUser.FirstName + " " + src.CreatedUser.LastName
                                ).Trim()
                                : string.Empty
                        )
                )
                .ForMember(
                    dest => dest.PictureUrl,
                    opt => opt.MapFrom(src => src.Picture != null ? src.Picture.URL : string.Empty)
                );
            CreateMap<CreateUpdatePostDto, Post>().ReverseMap();

            CreateMap<MedicalHistoryDto, MedicalHistory>().ReverseMap();
            CreateMap<CreateUpdateMedicalHistoryDto, MedicalHistory>().ReverseMap();

            CreateMap<DoctorWorkHourDto, DoctorWorkHour>()
                .ForMember(dest => dest.StartHour, opt => opt.MapFrom(src => src.StartTime.Hour))
                .ForMember(
                    dest => dest.StartMinute,
                    opt => opt.MapFrom(src => src.StartTime.Minute)
                )
                .ForMember(dest => dest.EndHour, opt => opt.MapFrom(src => src.EndTime.Hour))
                .ForMember(dest => dest.EndMinute, opt => opt.MapFrom(src => src.EndTime.Minute));
            CreateMap<DoctorWorkHour, DoctorWorkHourDto>()
                .ForMember(
                    dest => dest.StartTime,
                    opt =>
                        opt.MapFrom(src => new DateTime(1, 1, 1, src.StartHour, src.StartMinute, 0))
                )
                .ForMember(
                    dest => dest.EndTime,
                    opt => opt.MapFrom(src => new DateTime(1, 1, 1, src.EndHour, src.EndMinute, 0))
                );
            CreateMap<DoctorWorkHour, CreateUpdateDoctorWorKHourDto>();
            CreateMap<CreateUpdateDoctorWorKHourDto, DoctorWorkHour>();

            CreateMap<PatientBMIDto, PatientBMI>().ReverseMap();
            CreateMap<CreateUpdatePatientBMIDto, PatientBMI>().ReverseMap();

            CreateMap<PatientBloodPressureDto, PatientBloodPressure>().ReverseMap();
            CreateMap<CreateUpdatePatientBloodPressureDto, PatientBloodPressure>().ReverseMap();

            CreateMap<PatientGlycemicIndexDto, PatientGlycemicIndex>().ReverseMap();
            CreateMap<CreateUpdatePatientGlycemicIndexDto, PatientGlycemicIndex>().ReverseMap();

            CreateMap<NotificationTemplateDto, NotificationTemplate>();
            CreateMap<NotificationTemplate, NotificationTemplateDto>()
                .ForMember(dest => dest.ImageUrl, opt => opt.MapFrom(src => src.Image.URL));
            CreateMap<CreateUpdateNotificationTemplateDto, NotificationTemplate>().ReverseMap();

            CreateMap<NotificationHistoryDto, NotificationHistory>();
            CreateMap<NotificationHistory, NotificationHistoryDto>()
                .ForMember(
                    dest => dest.TemplateTitle,
                    opt => opt.MapFrom(src => src.NotificationTemplate.Title)
                )
                .ForMember(
                    dest => dest.UserFullName,
                    opt => opt.MapFrom(src => src.User.FirstName + " " + src.User.LastName)
                );
            CreateMap<CreateUpdateNotificationTemplateDto, NotificationTemplate>().ReverseMap();

            CreateMap<XML_CHECKIN, XML_CHECKINDto>().ReverseMap();
            CreateMap<XML_TONGHOP, XML_TONGHOPDto>().ReverseMap();
            CreateMap<XML_KSK, XML_KSKDto>().ReverseMap();
            CreateMap<XML_BNN, XML_BNNDto>().ReverseMap();
            CreateMap<XML_DBCLS, XML_DBCLSDto>().ReverseMap();
            CreateMap<XML_DVCLS, XML_DVCLSDto>().ReverseMap();
            CreateMap<XML_DVKTVTYT, XML_DVKTVTYTDto>().ReverseMap();
            CreateMap<XML_RESULT_EXAMINATION, XML_CHECKINDto>().ReverseMap();
            CreateMap<XML_KQ_KSK, XML_KQ_KSKDto>().ReverseMap();

            CreateMap<VNPayLog, VNPayLogDto>().ReverseMap();
            CreateMap<VNPayLog, CreateUpdateVNPayLogDto>().ReverseMap();



            CreateMap<CardType, CardTypeDto>().ReverseMap();
            CreateMap<CardType, CreateUpdateCardTypeDto>().ReverseMap();

            CreateMap<CreateUpdateCustomerCardDto, CardType>();

            CreateMap<CreateUpdateCustomerCardDto, CustomerCard>().ReverseMap();
            CreateMap<CustomerCardDto, CardType>();
            CreateMap<CustomerCard, CustomerCardDto>()
                .ForMember(dest => dest.CardTypeId, opt => opt.MapFrom(src => src.CardType != null ? src.CardType.Id : 0))
                .ForMember(dest => dest.CardTypeNo, opt => opt.MapFrom(src => src.CardType != null ? src.CardType.No : string.Empty))
                .ForMember(dest => dest.CardTypeName, opt => opt.MapFrom(src => src.CardType != null ? src.CardType.Name : string.Empty))
                .ForMember(dest => dest.UserFullName, opt => opt.MapFrom(src => src.User != null ? (src.User.FirstName + " " + src.User.LastName).Trim() : string.Empty))
                .ForMember(dest => dest.UserCode, opt => opt.MapFrom(src => src.User != null ? src.User.UserCode : string.Empty))
                .ForMember(dest => dest.CodeCompany, opt => opt.MapFrom(src => src.Company != null ? src.Company.Code : string.Empty))
                .ForMember(dest => dest.CompanyContractNo, opt => opt.MapFrom(src => src.Company != null ? src.Company.ContractNo : string.Empty))
                .ForMember(dest => dest.NameCompany, opt => opt.MapFrom(src => src.Company != null ? src.Company.Name : string.Empty));


            CreateMap<CreateUpdateCustomerCardDepositDto, CustomerCardDeposit>()
                .ForMember(dest => dest.AttachFiles, opt => opt.Ignore())
                .ReverseMap();
            CreateMap<CustomerCardDepositDto, CustomerCardDeposit>()
                .ForMember(dest => dest.DepositAmount, opt => opt.MapFrom(src => src.DepositAmount))
                .ForMember(dest => dest.AttachFiles, opt => opt.Ignore())
                ;
            CreateMap<CustomerCardDeposit, CustomerCardDepositDto>()
                .ForMember(dest => dest.DepositAmount, opt => opt.MapFrom(src => src.DepositAmount))
                .ForMember(dest => dest.CustomerCardNo, opt => opt.MapFrom(src => src.CustomerCard != null ? src.CustomerCard.No : string.Empty))
                .ForMember(dest => dest.CustomerCardId, opt => opt.MapFrom(src => src.CustomerCard != null ? src.CustomerCard.Id : 0))
                .ForMember(dest => dest.AttachFiles, opt => opt.MapFrom(src => src.AttachFiles != null ? src.AttachFiles.ToDictionary(x => x.File, x => x.AttachFileName) : new Dictionary<string, string>()));

            CreateMap<CreateUpdateCustomerCardPaymentDto, CustomerCardPayment>()
                .ForMember(dest => dest.AttachFiles, opt => opt.Ignore())
                .ReverseMap();
            CreateMap<CustomerCardPaymentDto, CustomerCardPayment>()
                .ForMember(dest => dest.AttachFiles, opt => opt.Ignore())
                ;
            CreateMap<CustomerCardPayment, CustomerCardPaymentDto>()
                .ForMember(dest => dest.CustomerCardNo, opt => opt.MapFrom(src => src.CustomerCard != null ? src.CustomerCard.No : string.Empty))
                .ForMember(dest => dest.UserFullName, opt => opt.MapFrom(src => src.CustomerCard != null ? (src.CustomerCard.User.FirstName + " " + src.CustomerCard.User.LastName).Trim() : string.Empty))
                .ForMember(dest => dest.CompanyName, opt => opt.MapFrom(src => src.CustomerCard != null ? src.CustomerCard.Company != null ? src.CustomerCard.Company.Name : string.Empty : string.Empty))
                .ForMember(dest => dest.CustomerCardId, opt => opt.MapFrom(src => src.CustomerCard != null ? src.CustomerCard.Id : 0))
                .ForMember(dest => dest.AttachFiles, opt => opt.MapFrom(src => src.AttachFiles != null ? src.AttachFiles.ToDictionary(x => x.File, x => x.AttachFileName) : new Dictionary<string, string>()));


            CreateMap<CreateUpdateAttachFileDto, AttachFile>().ReverseMap();
            CreateMap<AttachFileDto, AttachFile>().ReverseMap();

            CreateMap<QuickBookingDto, QuickBooking>();
            CreateMap<QuickBooking, QuickBookingDto>()
            .ForMember(
                dest => dest.UserId,
                opt => opt.MapFrom(src => src.User != null ? src.User.Id : Guid.Empty)
            )
            .ForMember(
                dest => dest.UserName,
                opt => opt.MapFrom(src => src.User != null ? src.User.UserCode : string.Empty)
            )
            .ForMember(
                dest => dest.ServiceName,
                opt => opt.MapFrom(src => src.Service.Name)
            )
            .ForMember(
                dest => dest.DoctorFullName,
                opt => opt.MapFrom(src => src.Doctor != null ? $"{src.Doctor.LastName} {src.Doctor.FirstName}" : string.Empty)
            )
            .ForMember(
                dest => dest.UserDateFullName,
                opt => opt.MapFrom(src => src.UserDateNavigation != null ? $"{src.UserDateNavigation.LastName} {src.UserDateNavigation.FirstName}" : string.Empty)
            );


            CreateMap<CreateUpdateSignGroupDto, SignGroup>().ReverseMap();
            CreateMap<SignGroupDto, SignGroup>().ReverseMap();

            CreateMap<CreateUpdateSignTemplateDto, SignTemplate>()
                .ForMember(dest => dest.Signers, opt => opt.Ignore())
                .ForMember(dest => dest.Departments, opt => opt.Ignore());
            CreateMap<SignTemplate, SignTemplateDto>()
                .ForMember(
                    dest => dest.SignGroupId,
                    opt => opt.MapFrom(src => src.SignGroup != null ? src.SignGroup.Id : 0)
                )
                .ForMember(
                    dest => dest.SignGroupName,
                    opt => opt.MapFrom(src => src.SignGroup != null ? src.SignGroup.Name : string.Empty)
                );
            CreateMap<SignTemplateDto, SignTemplate>();
            CreateMap<SignTemplateDepartment, SignTemplateDepartmentDto>()
                .ForMember(
                    dest => dest.DepartmentId,
                    opt => opt.MapFrom(src => src.Department != null ? src.Department.Id : Guid.Empty)
                )
                .ForMember(
                    dest => dest.DepartmentName,
                    opt => opt.MapFrom(src => src.Department != null ? src.Department.Name : string.Empty)
                );
            CreateMap<SignTemplateDepartmentDto, SignTemplateDepartment>();
            CreateMap<SignTemplateSigner, SignTemplateSignerDto>()
                .ForMember(
                    dest => dest.UserId,
                    opt => opt.MapFrom(src => src.User != null ? src.User.Id : Guid.Empty)
                )
                .ForMember(
                    dest => dest.Fullname,
                    opt => opt.MapFrom(src => src.User != null ? src.User.FirstName + " " + src.User.LastName : string.Empty)
                );
            CreateMap<SignTemplateSignerDto, SignTemplateSigner>();

            CreateMap<CreateUpdateSignatureApprovalDto, SignatureApproval>()
                .ForMember(dest => dest.Signers, opt => opt.Ignore())
                .ForMember(dest => dest.Departments, opt => opt.Ignore())
                .ForMember(dest => dest.Receivers, opt => opt.Ignore())
                .ForMember(dest => dest.AttachFiles, opt => opt.Ignore())
                .ForMember(dest => dest.Discussions, opt => opt.Ignore());
            CreateMap<SignatureApproval, SignatureApprovalDto>()
                .ForMember(
                    dest => dest.SignGroupId,
                    opt => opt.MapFrom(src => src.SignGroup != null ? src.SignGroup.Id : 0)
                )
                .ForMember(
                    dest => dest.SignGroupName,
                    opt => opt.MapFrom(src => src.SignGroup != null ? src.SignGroup.Name : string.Empty)
                )
                .ForMember(
                    dest => dest.UserId,
                    opt => opt.MapFrom(src => src.User != null ? src.User.Id : Guid.Empty)
                )
                .ForMember(
                    dest => dest.Fullname,
                    opt => opt.MapFrom(src => src.User != null ? $"{src.User.FirstName} {src.User.LastName}" : string.Empty)
                )
                .ForPath(
                    dest => dest.Signers,
                    opt => opt.MapFrom(src => src.Signers.Select(c => new SignatureApprovalSignerDto()
                    {
                        Id = c.Id,
                        UserId = c.UserId,
                        ApprovalDay = c.ApprovalDay,
                        Index = c.Index,
                        ApprovalId = c.ApprovalId,
                        IsDigSign = c.IsDigSign,
                        ApprovalDeadline = c.ApprovalDeadline,
                        Status = c.Status,
                        ApprovalDate = c.ApprovalDate,
                        Note = c.Note,
                        IsDeleted = c.IsDeleted,
                        Fullname = c.User != null ? $"{c.User.FirstName} {c.User.LastName}" : string.Empty
                    }))
                );
            CreateMap<SignatureApprovalDto, SignatureApproval>();
            CreateMap<SignatureApprovalDepartment, SignatureApprovalDepartmentDto>()
                .ForMember(
                    dest => dest.DepartmentId,
                    opt => opt.MapFrom(src => src.Department != null ? src.Department.Id : Guid.Empty)
                )
                .ForMember(
                    dest => dest.DepartmentName,
                    opt => opt.MapFrom(src => src.Department != null ? src.Department.Name : string.Empty)
                )
                .ForMember(
                    dest => dest.DepartmentParentCode,
                    opt => opt.MapFrom(src => src.Department != null ? src.Department.ParentCode : null)
                );
            CreateMap<SignatureApprovalDepartmentDto, SignatureApprovalDepartment>();
            CreateMap<SignatureApprovalSigner, SignatureApprovalSignerDto>()
                .ForMember(
                    dest => dest.UserId,
                    opt => opt.MapFrom(src => src.User != null ? src.User.Id : Guid.Empty)
                )
                .ForMember(
                    dest => dest.Fullname,
                    opt => opt.MapFrom(src => src.User != null ? src.User.FirstName + " " + src.User.LastName : string.Empty)
                );
            CreateMap<SignatureApprovalSignerDto, SignatureApprovalSigner>();
            CreateMap<SignatureApprovalReceiver, SignatureApprovalReceiverDto>()
                .ForMember(
                    dest => dest.UserId,
                    opt => opt.MapFrom(src => src.User != null ? src.User.Id : Guid.Empty)
                )
                .ForMember(
                    dest => dest.Fullname,
                    opt => opt.MapFrom(src => src.User != null ? src.User.FirstName + " " + src.User.LastName : string.Empty)
                );
            CreateMap<SignatureApprovalReceiverDto, SignatureApprovalReceiver>();
            CreateMap<SignatureApprovalAttachDto, SignatureApprovalAttach>().ReverseMap();
            CreateMap<ApprovalDiscussion, ApprovalDiscussionDto>()
                .ForMember(
                    dest => dest.UserId,
                    opt => opt.MapFrom(src => src.User != null ? src.User.Id : Guid.Empty)
                )
                .ForMember(
                    dest => dest.Fullname,
                    opt => opt.MapFrom(src => src.User != null ? src.User.FirstName + " " + src.User.LastName : string.Empty)
                );
            CreateMap<ApprovalDiscussionDto, ApprovalDiscussion>();
            CreateMap<CreateUpdateApprovalDiscussionDto, ApprovalDiscussion>().ReverseMap();
        }
    }
}