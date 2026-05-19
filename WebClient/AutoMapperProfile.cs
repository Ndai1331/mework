using AutoMapper;
using Contract;
using Contract.AppConfigs;
using Contract.Appointments;
using Contract.BloodPressures;
using Contract.BloodTypes;
using Contract.BMIs;
using Contract.Companies;
using Contract.Countrys;
using Contract.Departments;
using Contract.Districts;
using Contract.DoctorInfos;
using Contract.DoctorWorkHours;
using Contract.DocumentFiles;
using Contract.DocumentTypes;
using Contract.FileFolders;
using Contract.GlycemicIndexs;
using Contract.ICD10s;
using Contract.Identity.RoleManager;
using Contract.Identity.UserManager;
using Contract.IssuingAgencys;
using Contract.MedicalHistories;
using Contract.MeetingContents;
using Contract.MissonTasks;
using Contract.Notifications;
using Contract.NotificationTemplates;
using Contract.Patients.PatientBloodPressures;
using Contract.Patients.PatientBMIs;
using Contract.Patients.PatientGlycemicIndexs;
using Contract.Positions;
using Contract.PostCategories;
using Contract.Posts;
using Contract.Projects;
using Contract.ProjectTemplates;
using Contract.Provinces;
using Contract.QLDH_XML.XML_BNNs;
using Contract.QLDH_XML.XML_CHECKINs;
using Contract.QLDH_XML.XML_DBCLSs;
using Contract.QLDH_XML.XML_DVCLSs;
using Contract.QLDH_XML.XML_DVKTVTYTs;
using Contract.QLDH_XML.XML_KSKs;
using Contract.QLDH_XML.XML_TONGHOPs;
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
using Contract.UserTemplateSignFiles;
using Contract.Wards;
using Contract.WebBanners;
using Contract.WebMenus;
using Contract.WorkSchedules;
using Domain.QLDH_Entities;
using Domain.TheKhacHang;
using WebClient.Pages.Admin;
using WebClient.Pages.Client;

namespace WebClient
{
    public class AutoMapperProfile : Profile
    {
        public AutoMapperProfile()
        {
            CreateMap<ProjectTemplateDto, ProjectTemplateRequest>().ReverseMap();
            CreateMap<TaskTemplateDto, TaskTemplateRequest>().ReverseMap();

            CreateMap<UserTemplateSignFileDto, UserTemplateSignFileDto>();

            CreateMap<TemplateSignFileWithNavigationPropertiesDto, TemplateSignFileRequest>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.TemplateSignFile.Id))
                .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.TemplateSignFile.Name))
                .ForMember(
                    dest => dest.UrlFile,
                    opt => opt.MapFrom(src => src.TemplateSignFile.UrlFile)
                )
                .ForMember(dest => dest.Code, opt => opt.MapFrom(src => src.TemplateSignFile.Code))
                .ForMember(
                    dest => dest.CreateBy,
                    opt => opt.MapFrom(src => src.TemplateSignFile.CreatedBy)
                )
                .ForMember(
                    dest => dest.UserTemplateSignFiles,
                    c => c.MapFrom(m => m.UserTemplateSignFiles)
                );

            CreateMap<AppConfigDto, CreateUpdateAppConfigDto>().ReverseMap();

            CreateMap<AppointmentDto, Domain.Appointments.Appointment>().ReverseMap();
            CreateMap<AppointmentDto, CreateAppointmentDto>().ReverseMap();

            CreateMap<BloodPressureDto, Domain.BloodPressures.BloodPressure>().ReverseMap();
            CreateMap<BloodPressureDto, CreateUpdateBloodPressureDto>().ReverseMap();

            CreateMap<BloodTypeDto, Domain.BloodTypes.BloodType>().ReverseMap();
            CreateMap<BloodTypeDto, CreateUpdateBloodTypeDto>().ReverseMap();

            CreateMap<BMIDto, Domain.BMIs.BMI>().ReverseMap();
            CreateMap<BMIDto, CreateUpdateBMIDto>().ReverseMap();

            CreateMap<CompanyDto, Domain.Companies.Company>().ReverseMap();
            CreateMap<CompanyDto, CreateUpdateCompanyDto>().ReverseMap();

            CreateMap<CountryDto, Domain.Countrys.Country>().ReverseMap();
            CreateMap<CountryDto, CreateUpdateCountryDto>().ReverseMap();

            CreateMap<ProvinceDto, Domain.Provinces.Province>().ReverseMap();
            CreateMap<ProvinceDto, CreateUpdateProvinceDto>().ReverseMap();

            CreateMap<DistrictDto, Domain.Districts.District>().ReverseMap();
            CreateMap<DistrictDto, CreateUpdateDistrictDto>().ReverseMap();

            CreateMap<WardDto, Domain.Wards.Ward>().ReverseMap();
            CreateMap<WardDto, CreateUpdateWardDto>().ReverseMap();

            CreateMap<RoleDto, CreateUpdateRoleDto>().ReverseMap();

            CreateMap<ServiceTypeDto, Domain.ServiceTypes.ServiceType>().ReverseMap();
            CreateMap<ServiceTypeDto, CreateUpdateServiceTypeDto>().ReverseMap();

            CreateMap<ServiceDto, Domain.Services.Service>().ReverseMap();
            CreateMap<ServiceDto, CreateUpdateServiceDto>().ReverseMap();

            CreateMap<UserDto, CreateUserDto>().ReverseMap();
            CreateMap<UserDto, UpdateUserDto>().ReverseMap();
            CreateMap<UpdateUserDto, CreateUserDto>().ReverseMap();
            CreateMap<UserWithNavigationPropertiesDto, CreateUserDto>().ReverseMap();

            CreateMap<CreateUpdateUnitDto, UnitDto>().ReverseMap();
            CreateMap<UnitReviewDetailDto, CreateUpdateUnitReviewDetailDto>().ReverseMap();

            CreateMap<UnitReviewDto, CreateUpdateUnitReviewDto>().ReverseMap();
            CreateMap<UnitWithNavPropertiesDto, UnitReview.ReviewWithNavPropertiesModel>();

            CreateMap<UserDto, CreateUserDto>().ReverseMap();

            CreateMap<UnitReview.ReviewWithNavPropertiesModel, CreateUpdateUnitReviewDto>();

            CreateMap<UnitTypeDto, CreateUpdateUnitTypeDto>().ReverseMap();

            CreateMap<CreateUpdatePositionDto, PositionDto>().ReverseMap();

            CreateMap<DepartmentDto, CreateUpdateDepartmentDto>().ReverseMap();

            CreateMap<FileFolderDto, CreateUpdateFileFolderDto>().ReverseMap();

            CreateMap<GlycemicIndexDto, Domain.GlycemicIndexs.GlycemicIndex>().ReverseMap();
            CreateMap<GlycemicIndexDto, CreateUpdateGlycemicIndexDto>().ReverseMap();

            CreateMap<ICD10Dto, Domain.ICD10s.ICD10>().ReverseMap();
            CreateMap<ICD10Dto, CreateUpdateICD10Dto>().ReverseMap();

            CreateMap<DocumentTypeDto, CreateUpdateDocumentTypeDto>().ReverseMap();
            CreateMap<IssuingAgencyDto, CreateUpdateIssuingAgencyDto>().ReverseMap();
            CreateMap<DocumentFileDto, CreateUpdateDocumentFileDto>().ReverseMap();

            CreateMap<NotificationDto, UpdateNotification>().ReverseMap();
            CreateMap<SendingFileDto, CreateUpdateSendingFileDto>().ReverseMap();
            CreateMap<WorkScheduleDto, CreateUpdateWorkScheduleDto>().ReverseMap();
            CreateMap<MeetingContentDto, CreateUpdateMeetingContentDto>().ReverseMap();

            CreateMap<ProjectDto, CreateUpdateProjectDto>();
            CreateMap<MissionTaskDto, CreateMissionTaskDto>();
            CreateMap<MissionTaskDto, UpdateMissionTaskDto>();
            //175
            CreateMap<UpdateProjectTaskViewModel, UpdateMissionTaskDto>();
            CreateMap<MissionTaskDto, UpdateProjectTaskViewModel>();
            CreateMap<UserDto, UserIdentityDto>();
            CreateMap<UserDto, UpdateUserProfileRequestDto>();

            CreateMap<SpecialtyDto, Domain.Specialties.Specialty>().ReverseMap();
            CreateMap<SpecialtyDto, CreateUpdateSpecialtyDto>().ReverseMap();

            CreateMap<DoctorInfoDto, Domain.DoctorInfos.DoctorInfo>().ReverseMap();
            CreateMap<DoctorInfoDto, CreateUpdateDoctorInfoDto>().ReverseMap();
            CreateMap<WebBannerDto, Domain.WebBanners.WebBanner>().ReverseMap();
            CreateMap<WebBannerDto, CreateUpdateWebBannerDto>().ReverseMap();
            CreateMap<WebMenuDto, Domain.WebMenus.WebMenu>().ReverseMap();
            CreateMap<WebMenuDto, CreateUpdateWebMenuDto>().ReverseMap();

            CreateMap<PostCategoryDto, Domain.PostCategories.PostCategory>().ReverseMap();
            CreateMap<CreateUpdatePostCategoryDto, Domain.PostCategories.PostCategory>()
                .ReverseMap();
            CreateMap<PostCategoryDto, CreateUpdatePostCategoryDto>().ReverseMap();
            CreateMap<PostCategoryDto, BaseDto>();

            CreateMap<PostDto, Domain.Posts.Post>().ReverseMap();
            CreateMap<CreateUpdatePostDto, Domain.Posts.Post>().ReverseMap();
            CreateMap<PostDto, CreateUpdatePostDto>().ReverseMap();

            CreateMap<MedicalHistoryDto, Domain.MedicalHistories.MedicalHistory>().ReverseMap();
            CreateMap<MedicalHistoryDto, CreateUpdateMedicalHistoryDto>().ReverseMap();

            CreateMap<DoctorWorkHourDto, Domain.DoctorWorkHours.DoctorWorkHour>()
                .ForMember(dest => dest.StartHour, opt => opt.MapFrom(src => src.StartTime.Hour))
                .ForMember(
                    dest => dest.StartMinute,
                    opt => opt.MapFrom(src => src.StartTime.Minute)
                )
                .ForMember(dest => dest.EndHour, opt => opt.MapFrom(src => src.EndTime.Hour))
                .ForMember(dest => dest.EndMinute, opt => opt.MapFrom(src => src.EndTime.Minute));
            CreateMap<Domain.DoctorWorkHours.DoctorWorkHour, DoctorWorkHourDto>()
                .ForMember(
                    dest => dest.StartTime,
                    opt =>
                        opt.MapFrom(src => new DateTime(1, 1, 1, src.StartHour, src.StartMinute, 0))
                )
                .ForMember(
                    dest => dest.EndTime,
                    opt => opt.MapFrom(src => new DateTime(1, 1, 1, src.EndHour, src.EndMinute, 0))
                );

            CreateMap<CreateUpdateDoctorWorKHourDto, DoctorWorkHourDto>()
                .ForMember(
                    dest => dest.StartTime,
                    opt =>
                        opt.MapFrom(src => new DateTime(1, 1, 1, src.StartHour, src.StartMinute, 0))
                )
                .ForMember(
                    dest => dest.EndTime,
                    opt => opt.MapFrom(src => new DateTime(1, 1, 1, src.EndHour, src.EndMinute, 0))
                );
            CreateMap<DoctorWorkHourDto, CreateUpdateDoctorWorKHourDto>()
                .ForMember(dest => dest.StartHour, opt => opt.MapFrom(src => src.StartTime.Hour))
                .ForMember(
                    dest => dest.StartMinute,
                    opt => opt.MapFrom(src => src.StartTime.Minute)
                )
                .ForMember(dest => dest.EndHour, opt => opt.MapFrom(src => src.EndTime.Hour))
                .ForMember(dest => dest.EndMinute, opt => opt.MapFrom(src => src.EndTime.Minute));

            CreateMap<CreateUpdatePatientBMIDto, PatientBMIDto>().ReverseMap();
            CreateMap<CreateUpdatePatientBloodPressureDto, PatientBloodPressureDto>().ReverseMap();
            CreateMap<CreateUpdatePatientGlycemicIndexDto, PatientGlycemicIndexDto>().ReverseMap();

            CreateMap<CreateUpdateNotificationTemplateDto, NotificationTemplateDto>().ReverseMap();

            CreateMap<XML_CHECKIN, XML_CHECKINDto>().ReverseMap();
            CreateMap<XML_TONGHOP, XML_TONGHOPDto>().ReverseMap();
            CreateMap<XML_KSK, XML_KSKDto>().ReverseMap();
            CreateMap<XML_BNN, XML_BNNDto>().ReverseMap();
            CreateMap<XML_DBCLS, XML_DBCLSDto>().ReverseMap();
            CreateMap<XML_DVCLS, XML_DVCLSDto>().ReverseMap();
            CreateMap<XML_DVKTVTYT, XML_DVKTVTYTDto>().ReverseMap();


            CreateMap<CardTypeDto, CreateUpdateCardTypeDto>().ReverseMap();
            CreateMap<CustomerCardDto, CreateUpdateCustomerCardDto>().ReverseMap();
            CreateMap<CustomerCardDepositDto, CreateUpdateCustomerCardDepositDto>().ReverseMap();
            CreateMap<CustomerCardPaymentDto, CreateUpdateCustomerCardPaymentDto>().ReverseMap();
            CreateMap<AttachFileDto, CreateUpdateAttachFileDto>().ReverseMap();

            CreateMap<SignGroupDto, CreateUpdateSignGroupDto>().ReverseMap();
            CreateMap<SignTemplateDto, CreateUpdateSignTemplateDto>().ReverseMap();
            CreateMap<SignatureApprovalDto, CreateUpdateSignatureApprovalDto>().ReverseMap();
            CreateMap<ApprovalDiscussionDto, CreateUpdateApprovalDiscussionDto>().ReverseMap();
        }
    }
}
