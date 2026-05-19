using Core.Enum;
using Domain.AppHistories;
using Domain.AppointmentPayments;
using Domain.Appointments;
using Domain.AppointmentServices;
using Domain.BloodPressures;
using Domain.BMIs;
using Domain.Comments;
using Domain.Companies;
using Domain.Countrys;
using Domain.DoctorInfos;
using Domain.DoctorServices;
using Domain.DoctorSpecialties;
using Domain.DoctorWorkHours;
using Domain.DocumentFiles;
using Domain.FileVersions;
using Domain.GlycemicIndexs;
using Domain.ICD10s;
using Domain.MedicalHistories;
using Domain.MeetingContents;
using Domain.MissionTasks;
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
using Domain.SendingFiles;
using Domain.Services;
using Domain.ServiceTypes;
using Domain.SigningFiles;
using Domain.Signs.SignatureApprovals;
using Domain.Signs.SignGroups;
using Domain.Signs.SignTemplates;
using Domain.Specialties;
using Domain.UserDepartments;
using Domain.UserReviews;
using Domain.UserTasks;
using Domain.UserTemplateSignFiles;
using Domain.VNPays;
using Domain.Wards;
using Domain.WebBanners;
using Domain.WebMenus;
using Domain.WorkSchedules;
using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Identity.Users
{
    public class User : IdentityUser<Guid>
    {
        [NotMapped]
        public int Count { get; set; } = 0;
        public string UserCode { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public Gender Gender { get; set; } = Gender.Unknown;
        public DateTime DOB { get; set; } = DateTime.Now;

        public string PhoneNumber { get; set; }
        public bool IsActive { get; set; } = true;
        public bool IsDelete { get; set; }
        public string? RefreshToken { get; set; }

        public string? AvatarURL { get; set; }
        public string? SignImgageUrl { get; set; }
        public string? SignKey { get; set; }
        public string? SignSecrect { get; set; }

        public Guid? PositionId { get; set; }

        //Patient
        public Guid? BloodTypeId { set; get; }

        [Column(TypeName = "varchar(50)")]
        public string? CitizenIDNumber { get; set; }
        public bool? IsPatient { set; get; }
        public Guid? CountryId { get; set; }
        public Country? Country { set; get; }
        public Guid? ProvinceId { get; set; }
        public Guid? DistrictId { get; set; }
        public Guid? WardId { get; set; }
        public Ward? Ward { set; get; }
        public int? CompanyId { get; set; }
        public Company? Company { set; get; }
        public string? Address { get; set; }
        public Guid? DependsId { get; set; }
        public User? UserDepend { get; set; }
        public int? Relationship { get; set; }

        public DateTime CreatedDate { get; set; } = DateTime.Now;
        public DateTime ModifiedDate { get; set; } = DateTime.Now;
        public Guid? CreatedBy { get; set; }
        public Guid? ModifiedBy { get; set; }

        //naviagation
        public List<BMI> CreatedUserBMIs { get; set; }
        public List<BMI> ModifiedUserBMIs { get; set; }

        public List<PostCategory> CreatedUserPostCategories { get; set; }
        public List<PostCategory> ModifiedUserPostCategories { get; set; }

        public List<GlycemicIndex> CreatedUserGlycemicIndexs { get; set; }
        public List<GlycemicIndex> ModifiedUserGlycemicIndexs { get; set; }

        public List<BloodPressure> CreatedUserBloodPressures { get; set; }
        public List<BloodPressure> ModifiedUserBloodPressures { get; set; }

        public List<WebBanner> CreatedUserWebBanners { get; set; }
        public List<WebBanner> ModifiedUserWebBanners { get; set; }

        public List<WebMenu> CreatedUserWebMenus { get; set; }
        public List<WebMenu> ModifiedUserWebMenus { get; set; }

        public List<AppHistory> AppHistoryUsers { get; set; }

        public List<Post> CreatedUserPosts { get; set; }
        public List<Post> ModifiedUserPosts { get; set; }

        public List<Notification> Notifications { get; set; }
        public List<SigningFile> SenderSigningFiles { get; set; }
        public List<SigningFile> ReceiverSigningFiles { get; set; }

        public List<SendingFile> SenderSendingFiles { get; set; }
        public List<SendingFile> ReceiverSendingFiles { get; set; }

        public Position Position { get; set; }
        public List<UserDepartment> UserDepartments { get; set; }
        public List<FileVersion> EditedFileVersions { get; set; }
        public List<DocumentFile> CreatedFiles { get; set; }

        public List<WorkSchedule> WorkSchedules { get; set; }

        public List<MeetingContent> MeetingContents { get; set; }

        public List<ProjectMember> ProjectMembers { get; set; }
        public List<Project> Projects { get; set; }
        public List<MissionTask> MissionTasks { get; set; }

        //
        public List<UserTask> UserTasks { get; set; }
        public List<Comment> Comments { get; set; }

        public List<UserReview> Reviewers { get; set; }
        public List<UserReview> ReviewdPersons { get; set; }

        public List<ServiceType> CreatedUserServiceTypes { get; set; }
        public List<ServiceType> ModifiedUserServiceTypes { get; set; }
        public List<ICD10> CreatedUserICD10s { get; set; }
        public List<ICD10> ModifiedUserICD10s { get; set; }

        public List<Specialty> CreatedUserSpecialties { get; set; }
        public List<Specialty> ModifiedUserSpecialties { get; set; }

        // Doctor info
        public List<DoctorInfo> DoctorInfos { get; set; }
        public List<DoctorInfo> CreatedUserDoctorInfos { get; set; }
        public List<DoctorInfo> ModifiedUserDoctorInfos { get; set; }

        public List<Service> CreatedUserServices { get; set; }
        public List<Service> ModifiedUserServices { get; set; }

        // Doctor specialties
        public List<DoctorSpecialty> DoctorSpecialties { get; set; }
        public List<DoctorSpecialty> CreatedUserDoctorSpecialties { get; set; }
        public List<DoctorSpecialty> ModifiedUserDoctorSpecialties { get; set; }

        // Doctor services
        public List<DoctorService> DoctorServices { get; set; }
        public List<DoctorService> CreatedUserDoctorServices { get; set; }
        public List<DoctorService> ModifiedUserDoctorServices { get; set; }

        // Doctor work hour
        public List<DoctorWorkHour> DoctorWorkHours { get; set; }
        public List<DoctorWorkHour> CreatedUserDoctorWorkHours { get; set; }
        public List<DoctorWorkHour> ModifiedUserDoctorWorkHours { get; set; }

        // Appointment
        public List<Appointment> AppointmentPatients { get; set; }
        public List<Appointment> CreatedUserAppointments { get; set; }
        public List<Appointment> ModifiedUserAppointments { get; set; }

        // Appointment Payment
        public List<AppointmentPayment> CreatedUserAppointmentPayments { get; set; }
        public List<AppointmentPayment> ModifiedUserAppointmentPayments { get; set; }

        // Appointment Service
        public List<AppointmentService> CreatedUserAppointmentServices { get; set; }
        public List<AppointmentService> ModifiedUserAppointmentServices { get; set; }

        // MedicalHistory
        public List<MedicalHistory> UserMedicalHistories { get; set; }
        public List<MedicalHistory> CreatedUserMedicalHistories { get; set; }
        public List<MedicalHistory> ModifiedUserMedicalHistories { get; set; }

        public List<MedicalHistory> PatientMedicalHistories { get; set; }
        public List<UserTemplateSignFile> UserTemplateSignFiles { get; set; }

        //NotificationsTemplate
        public List<NotificationTemplate> CreatedUserNotificationTemplates { get; set; }
        public List<NotificationTemplate> ModifiedUserNotificationTemplates { get; set; }

        //NotificationsTemplate
        public List<NotificationHistory> UserNotificationHistories { get; set; }

        //Patient
        public List<PatientBMI> PatientBMIs { get; set; }
        public List<PatientBloodPressure> PatientBloodPressures { get; set; }
        public List<PatientGlycemicIndex> PatientGlycemicIndexs { get; set; }

        // VNPay log
        public List<VNPayLog> VNPayLogs { get; set; }
        public List<VNPayLog> CreatedUserVNPayLogs { get; set; }
        public List<VNPayLog> ModifiedUserVNPayLogs { get; set; }
        public List<ProjectTemplate> ProjectTemplates { get; set; }

        // Sign group
        public List<SignGroup> CreatedUserSignGroups { get; set; }
        public List<SignGroup> ModifiedUserSignGroups { get; set; }

        // Sign template
        public List<SignTemplate> CreatedUserSignTemplates { get; set; }
        public List<SignTemplate> ModifiedUserSignTemplates { get; set; }

        // Signature approval
        public List<SignatureApproval> CreatedUserSignatureApprovals { get; set; }
        public List<SignatureApproval> ModifiedUserSignatureApprovals { get; set; }
    }
}
