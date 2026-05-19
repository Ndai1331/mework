using Domain.AppConfigs;
using Domain.AppHistories;
using Domain.AppointmentPayments;
using Domain.Appointments;
using Domain.AppointmentServices;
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
using Domain.FileVersions;
using Domain.GlycemicIndexs;
using Domain.GreetingCards;
using Domain.ICD10s;
using Domain.Identity.RoleClaims;
using Domain.Identity.Roles;
using Domain.Identity.UserClaim;
using Domain.Identity.UserLogins;
using Domain.Identity.UserRoles;
using Domain.Identity.Users;
using Domain.Identity.UserTokens;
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
using Domain.TaskFiles;
using Domain.TaskTemplates;
using Domain.TemplateSignFiles;
using Domain.TheKhacHang;
using Domain.UnitReviewDetails;
using Domain.UnitReviews;
using Domain.Units;
using Domain.UnitTypes;
using Domain.UserDepartments;
using Domain.UserReviews;
using Domain.UserTasks;
using Domain.UserTemplateSignFiles;
using Domain.VNPays;
using Domain.Wards;
using Domain.WebBanners;
using Domain.WebMenus;
using Domain.WorkSchedules;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace SqlServ4r.EntityFramework
{
    public class DreamContext
        : IdentityDbContext<User, Role, Guid, UserClaim, UserRole, UserLogin, RoleClaim, UserToken>
    {
        public DbSet<PushNotification> PushNotifications { get; set; }
        public DbSet<QuickBooking> QuickBookings { get; set; }
        public DbSet<PushNotificationRole> PushNotificationRoles { get; set; }
        public DbSet<PushNotificationDepartment> PushNotificationDepartments { get; set; }
        public DbSet<PushNotificationUser> PushNotificationUsers { get; set; }

        public DbSet<ProjectTemplate> ProjectTemplates { get; set; }
        public DbSet<TaskTemplate> TaskTemplates { get; set; }
        public DbSet<AppHistory> AppHistories { get; set; }
        public DbSet<AppointmentPayment> AppointmentPayments { get; set; }
        public DbSet<Appointment> Appointments { get; set; }
        public DbSet<AppointmentService> AppointmentServices { get; set; }
        public DbSet<BloodPressure> BloodPressures { get; set; }
        public DbSet<BloodType> BloodTypes { get; set; }
        public DbSet<BMI> BMIs { get; set; }
        public DbSet<Country> Countrys { get; set; }
        public DbSet<Company> Companies { get; set; }
        public DbSet<UnitReview> UnitReviews { get; set; }
        public DbSet<Unit> Units { get; set; }
        public DbSet<UnitReviewDetail> UnitReviewDetails { get; set; }
        public DbSet<UnitType> UnitTypes { get; set; }

        public DbSet<Position> Positions { get; set; }

        public DbSet<Department> Departments { get; set; }
        public DbSet<District> Districts { get; set; }

        public DbSet<UserDepartment> UserDepartments { get; set; }

        public DbSet<FileFolder> FileFolders { get; set; }
        public DbSet<DocumentType> DocumentTypes { get; set; }
        public DbSet<IssuingAgency> IssuingAgencies { get; set; }
        public DbSet<MedicalHistory> MedicalHistories { get; set; }
        public DbSet<DocumentFile> DocumentFiles { get; set; }
        public DbSet<MyFile> MyFiles { get; set; }
        public DbSet<GlycemicIndex> GlycemicIndexs { get; set; }
        public DbSet<FileVersion> FileVersions { get; set; }

        public DbSet<SendingFile> SendingFiles { get; set; }
        public DbSet<SigningFile> SigningFiles { get; set; }
        public DbSet<Service> Services { get; set; }
        public DbSet<ServiceType> ServiceTypes { get; set; }
        public DbSet<Notification> Notifications { get; set; }
        public DbSet<NotificationHistory> NotificationHistories { get; set; }
        public DbSet<NotificationTemplate> NotificationTemplates { get; set; }

        public DbSet<WorkSchedule> WorkSchedules { get; set; }
        public DbSet<MeetingContent> MeetingContents { get; set; }
        public DbSet<AppConfig> AppConfigs { get; set; }
        public DbSet<StaticFile> StaticFiles { get; set; }

        public DbSet<Project> Projects { get; set; }
        public DbSet<Province> Provinces { get; set; }
        public DbSet<PostCategory> PostCategories { get; set; }
        public DbSet<Post> Posts { get; set; }
        public DbSet<ProjectMember> ProjectMembers { get; set; }
        public DbSet<MissionTask> MissionTasks { get; set; }
        public DbSet<UserTask> UserTask { get; set; }
        public DbSet<Ward> Wards { get; set; }
        public DbSet<WebBanner> WebBanners { get; set; }
        public DbSet<WebMenu> WebMenus { get; set; }

        public DbSet<Comment> Comments { get; set; }
        public DbSet<TaskFile> TaskFiles { get; set; }
        public DbSet<TemplateSignFile> TemplateSignFiles { get; set; }
        public DbSet<UserTemplateSignFile> UserTemplateSignFiles { get; set; }
        public DbSet<UserReview> UserReviews { get; set; }

        public DbSet<GreetingCard> GreetingCards { get; set; }
        public DbSet<ICD10> ICD10s { get; set; }

        public DbSet<Specialty> Specialties { get; set; }
        public DbSet<DoctorInfo> DoctorInfos { get; set; }
        public DbSet<DoctorSpecialty> DoctorSpecialties { get; set; }
        public DbSet<DoctorService> DoctorServices { get; set; }
        public DbSet<DoctorWorkHour> DoctorWorkHours { get; set; }
        public DbSet<PatientBMI> PatientBMIs { get; set; }
        public DbSet<PatientGlycemicIndex> PatientGlycemicIndexs { get; set; }
        public DbSet<PatientBloodPressure> PatientBloodPressures { get; set; }

        public DbSet<VNPayLog> VNPayLogs { get; set; }

        public DbSet<AttachFile> AttachFiles { get; set; }
        public DbSet<CustomerCardDeposit> CustomerCardDeposits { get; set; }
        public DbSet<CustomerCardPayment> CustomerCardPayments { get; set; }
        public DbSet<CustomerCard> CustomerCards { get; set; }
        public DbSet<CardType> CardTypes { get; set; }

        public DbSet<SignGroup> SignGroups { get; set; }
        public DbSet<SignTemplate> SignTemplates { get; set; }
        public DbSet<SignTemplateSigner> SignTemplateSigners { get; set; }
        public DbSet<SignTemplateDepartment> SignTemplateDepartments { get; set; }
        public DbSet<ApprovalDiscussion> ApprovalDiscussions { get; set; }
        public DbSet<SignatureApproval> SignatureApprovals { get; set; }
        public DbSet<SignatureApprovalAttach> SignatureApprovalAttaches { get; set; }
        public DbSet<SignatureApprovalDepartment> SignatureApprovalDepartments { get; set; }
        public DbSet<SignatureApprovalReceiver> SignatureApprovalReceivers { get; set; }
        public DbSet<SignatureApprovalSigner> SignatureApprovalSigners { get; set; }

        public DreamContext(DbContextOptions<DreamContext> options)
            : base(options) { }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            //default ondelete cascade
            //get rid of prefix Asp
            foreach (var entityType in builder.Model.GetEntityTypes())
            {
                var tableName = entityType.GetTableName();
                if (!string.IsNullOrEmpty(tableName) && tableName.StartsWith("AspNet"))
                {
                    entityType.SetTableName(tableName.Substring(6));
                }
            }

            builder.Entity<QuickBooking>(entity =>
            {
                entity.HasKey(p => p.Id);
            });

            builder.Entity<PushNotification>(entity =>
            {
                entity.HasKey(p => p.Id);
            });

            builder.Entity<PushNotificationUser>(entity =>
            {
                entity.HasKey(p => p.Id);
                entity
                    .HasOne<PushNotification>(x => x.PushNotification)
                    .WithMany(x => x.Users)
                    .HasForeignKey(x => x.PushNotificationId);
            });
            builder.Entity<PushNotificationRole>(entity =>
            {
                entity.HasKey(p => p.Id);
                entity
                    .HasOne<PushNotification>(x => x.PushNotification)
                    .WithMany(x => x.Roles)
                    .HasForeignKey(x => x.PushNotificationId);
            });

            builder.Entity<PushNotificationDepartment>(entity =>
            {
                entity.HasKey(p => p.Id);
                entity
                    .HasOne<PushNotification>(x => x.PushNotification)
                    .WithMany(x => x.Departments)
                    .HasForeignKey(x => x.PushNotificationId);
            });

            builder.Entity<ProjectTemplate>(entity =>
            {
                entity.HasKey(p => p.Id);
                entity
                    .HasOne<User>(x => x.CreatedByUser)
                    .WithMany(x => x.ProjectTemplates)
                    .HasForeignKey(x => x.CreatedByUserId);
            });

            builder.Entity<TaskTemplate>(entity =>
            {
                entity.HasKey(p => p.Id);
                entity
                    .HasOne<ProjectTemplate>(x => x.ProjectTemplate)
                    .WithMany(x => x.TaskTemplates)
                    .HasForeignKey(x => x.ProjectTemplateId);
            });

            builder.Entity<MyFile>(entity =>
            {
                entity.HasKey(p => p.Id);
                entity
                    .HasOne<DocumentFile>(x => x.DocumentFile)
                    .WithMany(x => x.MyFiles)
                    .HasForeignKey(x => x.DocumentFileId);
            });

            builder
                .Entity<AppHistory>()
                .HasOne<User>(x => x.User)
                .WithMany(x => x.AppHistoryUsers)
                .HasForeignKey(x => x.UserId);

            builder.Entity<AppointmentPayment>().HasKey(sc => new { sc.Id });
            builder
                .Entity<AppointmentPayment>()
                .HasOne<User>(x => x.CreatedUser)
                .WithMany(x => x.CreatedUserAppointmentPayments)
                .HasForeignKey(x => x.CreatedBy)
                .OnDelete(DeleteBehavior.Restrict);

            builder
                .Entity<AppointmentPayment>()
                .HasOne<User>(x => x.ModifiedUser)
                .WithMany(x => x.ModifiedUserAppointmentPayments)
                .HasForeignKey(x => x.ModifiedBy)
                .OnDelete(DeleteBehavior.Restrict);

            builder
                .Entity<AppointmentPayment>()
                .HasOne<Appointment>(x => x.Appointment)
                .WithMany(x => x.AppointmentPayments)
                .HasForeignKey(x => x.AppointmentId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Appointment>().HasKey(sc => new { sc.Id });
            builder
                .Entity<Appointment>()
                .HasOne<User>(x => x.CreatedUser)
                .WithMany(x => x.CreatedUserAppointments)
                .HasForeignKey(x => x.CreatedBy)
                .OnDelete(DeleteBehavior.Restrict);

            builder
                .Entity<Appointment>()
                .HasOne<User>(x => x.ModifiedUser)
                .WithMany(x => x.ModifiedUserAppointments)
                .HasForeignKey(x => x.ModifiedBy)
                .OnDelete(DeleteBehavior.Restrict);

            builder
                .Entity<Appointment>()
                .HasOne<User>(x => x.Patient)
                .WithMany(x => x.AppointmentPatients)
                .HasForeignKey(x => x.PatientId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<AppointmentService>().HasKey(sc => new { sc.Id });
            builder
                .Entity<AppointmentService>()
                .HasOne<User>(x => x.CreatedUser)
                .WithMany(x => x.CreatedUserAppointmentServices)
                .HasForeignKey(x => x.CreatedBy)
                .OnDelete(DeleteBehavior.Restrict);

            builder
                .Entity<AppointmentService>()
                .HasOne<User>(x => x.ModifiedUser)
                .WithMany(x => x.ModifiedUserAppointmentServices)
                .HasForeignKey(x => x.ModifiedBy)
                .OnDelete(DeleteBehavior.Restrict);

            builder
                .Entity<AppointmentService>()
                .HasOne<Appointment>(x => x.Appointment)
                .WithMany(x => x.AppointmentServices)
                .HasForeignKey(x => x.AppointmentId)
                .OnDelete(DeleteBehavior.Restrict);

            builder
                .Entity<AppointmentService>()
                .HasOne<Service>(x => x.Service)
                .WithMany(x => x.AppointmentServices)
                .HasForeignKey(x => x.ServiceId)
                .OnDelete(DeleteBehavior.Restrict);

            builder
                .Entity<BloodPressure>()
                .HasOne<User>(x => x.CreatedUser)
                .WithMany(x => x.CreatedUserBloodPressures)
                .HasForeignKey(x => x.CreatedBy)
                .OnDelete(DeleteBehavior.Restrict);

            builder
                .Entity<BloodPressure>()
                .HasOne<User>(x => x.ModifiedUser)
                .WithMany(x => x.ModifiedUserBloodPressures)
                .HasForeignKey(x => x.ModifiedBy)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<BloodType>(entity =>
            {
                entity.HasKey(p => p.Id);
                entity.HasIndex(p => p.Name).IsUnique(true);
                entity.HasIndex(p => p.Code).IsUnique(true);
            });

            builder
                .Entity<BMI>()
                .HasOne<User>(x => x.CreatedUser)
                .WithMany(x => x.CreatedUserBMIs)
                .HasForeignKey(x => x.CreatedBy)
                .OnDelete(DeleteBehavior.Restrict);

            builder
                .Entity<BMI>()
                .HasOne<User>(x => x.ModifiedUser)
                .WithMany(x => x.ModifiedUserBMIs)
                .HasForeignKey(x => x.ModifiedBy)
                .OnDelete(DeleteBehavior.Restrict);

            builder
                .Entity<PostCategory>()
                .HasOne<User>(x => x.CreatedUser)
                .WithMany(x => x.CreatedUserPostCategories)
                .HasForeignKey(x => x.CreatedBy)
                .OnDelete(DeleteBehavior.Restrict);

            builder
                .Entity<PostCategory>()
                .HasOne<User>(x => x.ModifiedUser)
                .WithMany(x => x.ModifiedUserPostCategories)
                .HasForeignKey(x => x.ModifiedBy)
                .OnDelete(DeleteBehavior.Restrict);

            builder
                .Entity<Post>()
                .HasOne<User>(x => x.CreatedUser)
                .WithMany(x => x.CreatedUserPosts)
                .HasForeignKey(x => x.CreatedBy)
                .OnDelete(DeleteBehavior.Restrict);

            builder
                .Entity<Post>()
                .HasOne<User>(x => x.ModifiedUser)
                .WithMany(x => x.ModifiedUserPosts)
                .HasForeignKey(x => x.ModifiedBy)
                .OnDelete(DeleteBehavior.Restrict);

            builder
                .Entity<Post>()
                .HasOne<PostCategory>(x => x.PostCategory)
                .WithMany(x => x.Posts)
                .HasForeignKey(x => x.PostCategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Country>(entity =>
            {
                entity.HasKey(p => p.Id);
                entity.HasIndex(p => p.Name).IsUnique(true);
                entity.HasIndex(p => p.Code).IsUnique(true);
            });

            builder.Entity<Company>(entity =>
            {
                entity.HasKey(p => p.Id);
                entity.HasIndex(p => p.Name).IsUnique(true);
                entity.HasIndex(p => p.Code).IsUnique(true);
            });

            //relative n-n : unit - unit_reviewdetail - review
            builder.Entity<UnitReviewDetail>().HasKey(sc => new { sc.Id });
            builder
                .Entity<UnitReviewDetail>()
                .HasOne<UnitReview>(x => x.UnitReview)
                .WithMany(x => x.UnitReviewDetails)
                .HasForeignKey(x => x.UnitReviewId);

            builder
                .Entity<UnitReviewDetail>()
                .HasOne<Unit>(x => x.Unit)
                .WithMany(x => x.UnitReviewDetails)
                .HasForeignKey(x => x.UnitId);

            //relative 1-n : unit type - unit
            builder
                .Entity<Unit>()
                .HasOne<UnitType>(x => x.UnitType)
                .WithMany(x => x.Units)
                .HasForeignKey(x => x.UnitTypeId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.SetNull);

            //================SS2

            //relative 1-n : position  - user
            builder
                .Entity<User>()
                .HasOne<Position>(x => x.Position)
                .WithMany(x => x.Users)
                .HasForeignKey(x => x.PositionId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.SetNull);

            builder
                .Entity<User>()
                .HasOne<Country>(x => x.Country)
                .WithMany(x => x.Users)
                .HasForeignKey(x => x.CountryId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.SetNull);

            builder
                .Entity<User>()
                .HasOne<Ward>(x => x.Ward)
                .WithMany(x => x.Users)
                .HasForeignKey(x => x.WardId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.SetNull);

            builder
                .Entity<User>()
                .HasOne<Company>(x => x.Company)
                .WithMany(x => x.Users)
                .HasForeignKey(x => x.CompanyId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.SetNull);

            // relative n-n : user - user_department -  department
            // when you delete department then it delete userdepartment record correspond
            builder
                .Entity<UserDepartment>()
                .HasKey(sc => new
                {
                    sc.Id,
                    sc.DepartmentId,
                    sc.UserId
                });
            builder
                .Entity<UserDepartment>()
                .HasOne<User>(x => x.User)
                .WithMany(x => x.UserDepartments)
                .HasForeignKey(x => x.UserId);

            builder
                .Entity<UserDepartment>()
                .HasOne<Department>(x => x.Department)
                .WithMany(x => x.UserDepartments)
                .HasForeignKey(x => x.DepartmentId);

            builder
                .Entity<GlycemicIndex>()
                .HasOne<User>(x => x.CreatedUser)
                .WithMany(x => x.CreatedUserGlycemicIndexs)
                .HasForeignKey(x => x.CreatedBy)
                .OnDelete(DeleteBehavior.Restrict);

            builder
                .Entity<GlycemicIndex>()
                .HasOne<User>(x => x.ModifiedUser)
                .WithMany(x => x.ModifiedUserGlycemicIndexs)
                .HasForeignKey(x => x.ModifiedBy)
                .OnDelete(DeleteBehavior.Restrict);

            builder
                .Entity<SigningFile>()
                .HasOne<DocumentFile>(x => x.DocumentFile)
                .WithMany(x => x.SigningFiles)
                .HasForeignKey(x => x.FileId)
                .OnDelete(DeleteBehavior.Restrict);

            //FILE MANAGER
            builder
                .Entity<DocumentFile>()
                .HasOne<IssuingAgency>(x => x.IssuingAgency)
                .WithMany(x => x.DocumentFiles)
                .HasForeignKey(x => x.IssuingAgencyId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.SetNull);

            // if have a foreign key references to FileFolder then forbidden Deletetion
            builder
                .Entity<DocumentFile>()
                .HasOne<FileFolder>(x => x.FileFolder)
                .WithMany(x => x.Files)
                .HasForeignKey(x => x.DocumentFolderId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.SetNull);

            builder
                .Entity<DocumentFile>()
                .HasOne<User>(x => x.User)
                .WithMany(x => x.CreatedFiles)
                .HasForeignKey(x => x.CreatedBy)
                .OnDelete(DeleteBehavior.Restrict);

            builder
                .Entity<DocumentFile>()
                .HasOne<DocumentType>(x => x.DocumentType)
                .WithMany(x => x.DocumentFiles)
                .HasForeignKey(x => x.DocumentTypeId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.SetNull);

            builder
                .Entity<FileVersion>()
                .HasOne<DocumentFile>(x => x.DocumentFile)
                .WithMany(x => x.FileVersions)
                .HasForeignKey(x => x.FileId)
                .OnDelete(DeleteBehavior.Restrict);

            builder
                .Entity<FileVersion>()
                .HasOne<User>(x => x.User)
                .WithMany(x => x.EditedFileVersions)
                .HasForeignKey(x => x.EditBy)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<TemplateSignFile>().HasKey(sc => new { sc.Id });

            builder.Entity<UserTemplateSignFile>().HasKey(sc => new { sc.Id });
            builder
                .Entity<UserTemplateSignFile>()
                .HasOne<User>(x => x.SignUser)
                .WithMany(x => x.UserTemplateSignFiles)
                .HasForeignKey(x => x.SignUserId)
                .OnDelete(DeleteBehavior.Restrict);

            builder
                .Entity<UserTemplateSignFile>()
                .HasOne<TemplateSignFile>(x => x.TemplateSignFile)
                .WithMany(x => x.UserTemplateSignFiles)
                .HasForeignKey(x => x.TemplateId)
                .OnDelete(DeleteBehavior.Restrict);

            // user - sendingfile - file

            builder.Entity<SendingFile>().HasKey(sc => new { sc.Id });

            builder
                .Entity<SendingFile>()
                .HasOne<User>(x => x.ReceiverUser)
                .WithMany(x => x.ReceiverSendingFiles)
                .HasForeignKey(x => x.ReceiverId)
                .OnDelete(DeleteBehavior.Restrict);

            builder
                .Entity<SendingFile>()
                .HasOne<User>(x => x.SenderUser)
                .WithMany(x => x.SenderSendingFiles)
                .HasForeignKey(x => x.SenderId);

            builder
                .Entity<SendingFile>()
                .HasOne<DocumentFile>(x => x.DocumentFile)
                .WithMany(x => x.SendingFiles)
                .HasForeignKey(x => x.FileId);

            // user - signing - file

            builder.Entity<SigningFile>().HasKey(sc => new { sc.Id });

            builder
                .Entity<SigningFile>()
                .HasOne<User>(x => x.ReceiverUser)
                .WithMany(x => x.ReceiverSigningFiles)
                .HasForeignKey(x => x.ReceiverId)
                .OnDelete(DeleteBehavior.Restrict);

            builder
                .Entity<SigningFile>()
                .HasOne<User>(x => x.SenderUser)
                .WithMany(x => x.SenderSigningFiles)
                .HasForeignKey(x => x.SenderId);

            builder
                .Entity<SigningFile>()
                .HasOne<DocumentFile>(x => x.DocumentFile)
                .WithMany(x => x.SigningFiles)
                .HasForeignKey(x => x.FileId);

            //service
            builder.Entity<Service>().HasKey(sc => new { sc.Id });
            builder
                .Entity<Service>()
                .HasOne<StaticFile>(x => x.ImageFile)
                .WithMany(x => x.Services)
                .HasForeignKey(x => x.ImageId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Service>().HasKey(sc => new { sc.Id });
            builder
                .Entity<Service>()
                .HasOne<ServiceType>(x => x.ServiceType)
                .WithMany(x => x.Services)
                .HasForeignKey(x => x.ServiceTypeId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Service>().HasKey(sc => new { sc.Id });
            builder
                .Entity<Service>()
                .HasOne<User>(x => x.CreatedUser)
                .WithMany(x => x.CreatedUserServices)
                .HasForeignKey(x => x.CreatedBy)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Service>().HasKey(sc => new { sc.Id });
            builder
                .Entity<Service>()
                .HasOne<User>(x => x.ModifiedUser)
                .WithMany(x => x.ModifiedUserServices)
                .HasForeignKey(x => x.ModifiedBy)
                .OnDelete(DeleteBehavior.Restrict);

            //service type
            builder.Entity<ServiceType>().HasKey(sc => new { sc.Id });
            builder
                .Entity<ServiceType>()
                .HasOne<StaticFile>(x => x.ImageFile)
                .WithMany(x => x.ServiceTypes)
                .HasForeignKey(x => x.ImageId)
                .OnDelete(DeleteBehavior.Restrict);
            builder
                .Entity<ServiceType>()
                .HasOne<User>(x => x.CreatedUser)
                .WithMany(x => x.CreatedUserServiceTypes)
                .HasForeignKey(x => x.CreatedBy)
                .OnDelete(DeleteBehavior.Restrict);

            builder
                .Entity<ServiceType>()
                .HasOne<User>(x => x.ModifiedUser)
                .WithMany(x => x.ModifiedUserServiceTypes)
                .HasForeignKey(x => x.ModifiedBy)
                .OnDelete(DeleteBehavior.Restrict);

            //ICD10
            builder.Entity<ICD10>().HasKey(sc => new { sc.Id });
            builder
                .Entity<ICD10>()
                .HasOne<User>(x => x.CreatedUser)
                .WithMany(x => x.CreatedUserICD10s)
                .HasForeignKey(x => x.CreatedBy)
                .OnDelete(DeleteBehavior.Restrict);

            builder
                .Entity<ICD10>()
                .HasOne<User>(x => x.ModifiedUser)
                .WithMany(x => x.ModifiedUserICD10s)
                .HasForeignKey(x => x.ModifiedBy)
                .OnDelete(DeleteBehavior.Restrict);

            builder
                .Entity<Notification>()
                .HasKey(sc => new
                {
                    sc.Id,
                    sc.DestinationCode,
                    sc.ReceiverId
                });

            builder
                .Entity<Notification>()
                .HasOne<User>(x => x.User)
                .WithMany(x => x.Notifications)
                .HasForeignKey(x => x.ReceiverId);

            builder.Entity<NotificationHistory>().HasKey(sc => new { sc.Id });

            builder.Entity<NotificationTemplate>().HasKey(sc => new { sc.Id });
            builder
                .Entity<NotificationTemplate>()
                .HasOne<User>(x => x.CreatedUser)
                .WithMany(x => x.CreatedUserNotificationTemplates)
                .HasForeignKey(x => x.CreatedBy);

            builder
                .Entity<NotificationTemplate>()
                .HasOne<User>(x => x.ModifiedUser)
                .WithMany(x => x.ModifiedUserNotificationTemplates)
                .HasForeignKey(x => x.ModifiedBy);

            builder
                .Entity<WorkSchedule>()
                .HasOne<User>(x => x.User)
                .WithMany(x => x.WorkSchedules)
                .HasForeignKey(x => x.CreatedBy)
                .IsRequired(true)
                .OnDelete(DeleteBehavior.Restrict);

            builder
                .Entity<MeetingContent>()
                .HasOne<User>(x => x.User)
                .WithMany(x => x.MeetingContents)
                .HasForeignKey(x => x.CreatedBy)
                .IsRequired(true)
                .OnDelete(DeleteBehavior.Restrict);

            builder
                .Entity<AppConfig>()
                .HasOne<StaticFile>(x => x.IconFile)
                .WithMany(x => x.AppConfigIcons)
                .HasForeignKey(x => x.IconId)
                .OnDelete(DeleteBehavior.Restrict);

            builder
                .Entity<AppConfig>()
                .HasOne<StaticFile>(x => x.LogoFile)
                .WithMany(x => x.AppConfigLogos)
                .HasForeignKey(x => x.LogoId)
                .OnDelete(DeleteBehavior.Restrict);

            //Project

            builder
                .Entity<Project>()
                .HasOne<User>(x => x.User)
                .WithMany(x => x.Projects)
                .HasForeignKey(x => x.CreatedBy)
                .OnDelete(DeleteBehavior.Restrict);

            builder
                .Entity<Project>()
                .HasOne<Department>(x => x.Department)
                .WithMany(x => x.Projects)
                .HasForeignKey(x => x.DepartmentId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.SetNull);

            //relative 1-n : Ward  - District
            builder
                .Entity<Ward>()
                .HasOne<District>(x => x.District)
                .WithMany(x => x.Wards)
                .HasForeignKey(x => x.DistrictId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.SetNull);

            //relative 1-n : District  - Province
            builder
                .Entity<District>()
                .HasOne<Province>(x => x.Province)
                .WithMany(x => x.Districts)
                .HasForeignKey(x => x.ProvinceId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.SetNull);

            builder.Entity<Province>(entity =>
            {
                entity.HasKey(p => p.Id);
                entity.HasIndex(p => p.Name).IsUnique(true);
                entity.HasIndex(p => p.Code).IsUnique(true);
            });

            builder
                .Entity<ProjectMember>()
                .HasOne<Project>(x => x.Project)
                .WithMany(x => x.ProjectMembers)
                .HasForeignKey(x => x.ProjectId)
                .OnDelete(DeleteBehavior.Restrict);

            builder
                .Entity<ProjectMember>()
                .HasOne<User>(x => x.User)
                .WithMany(x => x.ProjectMembers)
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            builder
                .Entity<MissionTask>()
                .HasOne<Project>(x => x.Project)
                .WithMany(x => x.MissionTasks)
                .HasForeignKey(x => x.ProjectId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.Restrict);

            builder
                .Entity<MissionTask>()
                .HasOne<User>(x => x.User)
                .WithMany(x => x.MissionTasks)
                .HasForeignKey(x => x.CreatedBy)
                .OnDelete(DeleteBehavior.Restrict);

            builder
                .Entity<UserTask>()
                .HasKey(sc => new
                {
                    sc.Id,
                    sc.UserId,
                    sc.TaskId
                });

            builder
                .Entity<UserTask>()
                .HasOne<User>(x => x.User)
                .WithMany(x => x.UserTasks)
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            builder
                .Entity<UserTask>()
                .HasOne<MissionTask>(x => x.MissionTask)
                .WithMany(x => x.UserTasks)
                .HasForeignKey(x => x.TaskId);

            builder
                .Entity<Comment>()
                .HasOne<User>(x => x.User)
                .WithMany(x => x.Comments)
                .HasForeignKey(x => x.CreatedBy)
                .OnDelete(DeleteBehavior.Restrict);

            builder
                .Entity<TaskFile>()
                .HasKey(sc => new
                {
                    sc.Id,
                    sc.FileId,
                    sc.TaskId
                });

            builder
                .Entity<TaskFile>()
                .HasOne<MissionTask>(x => x.MissionTask)
                .WithMany(x => x.TaskFiles)
                .HasForeignKey(x => x.TaskId);

            builder
                .Entity<TaskFile>()
                .HasOne<StaticFile>(x => x.StaticFile)
                .WithMany(x => x.TaskFiles)
                .HasForeignKey(x => x.FileId);

            builder
                .Entity<UserReview>()
                .HasOne<User>(x => x.Reviewer)
                .WithMany(x => x.Reviewers)
                .HasForeignKey(x => x.ReviewerId)
                .OnDelete(DeleteBehavior.Restrict);

            builder
                .Entity<UserReview>()
                .HasOne<User>(x => x.ReviewedPerson)
                .WithMany(x => x.ReviewdPersons)
                .HasForeignKey(x => x.ReviewedPersonId)
                .OnDelete(DeleteBehavior.Restrict);

            //specialty
            builder.Entity<Specialty>().HasKey(sc => new { sc.Id });
            builder
                .Entity<Specialty>()
                .HasOne<StaticFile>(x => x.ImageFile)
                .WithMany(x => x.Specialties)
                .HasForeignKey(x => x.ImageId)
                .OnDelete(DeleteBehavior.Restrict);
            builder
                .Entity<Specialty>()
                .HasOne<User>(x => x.CreatedUser)
                .WithMany(x => x.CreatedUserSpecialties)
                .HasForeignKey(x => x.CreatedBy)
                .OnDelete(DeleteBehavior.Restrict);

            builder
                .Entity<Specialty>()
                .HasOne<User>(x => x.ModifiedUser)
                .WithMany(x => x.ModifiedUserSpecialties)
                .HasForeignKey(x => x.ModifiedBy)
                .OnDelete(DeleteBehavior.Restrict);

            //DoctorInfo
            builder.Entity<DoctorInfo>().HasKey(sc => new { sc.Id });
            builder
                .Entity<DoctorInfo>()
                .HasOne<User>(x => x.Doctor)
                .WithMany(x => x.DoctorInfos)
                .HasForeignKey(x => x.DoctorId)
                .OnDelete(DeleteBehavior.Restrict);
            builder
                .Entity<DoctorInfo>()
                .HasOne<User>(x => x.CreatedUser)
                .WithMany(x => x.CreatedUserDoctorInfos)
                .HasForeignKey(x => x.CreatedBy)
                .OnDelete(DeleteBehavior.Restrict);
            builder
                .Entity<DoctorInfo>()
                .HasOne<User>(x => x.ModifiedUser)
                .WithMany(x => x.ModifiedUserDoctorInfos)
                .HasForeignKey(x => x.ModifiedBy)
                .OnDelete(DeleteBehavior.Restrict);
            builder
                .Entity<DoctorInfo>()
                .HasOne<StaticFile>(x => x.ImageFile)
                .WithMany(x => x.DoctorInfos)
                .HasForeignKey(x => x.ImageId)
                .OnDelete(DeleteBehavior.Restrict);

            // Doctor specialties
            builder.Entity<DoctorSpecialty>().HasKey(sc => new { sc.Id });
            builder
                .Entity<DoctorSpecialty>()
                .HasOne<User>(x => x.Doctor)
                .WithMany(x => x.DoctorSpecialties)
                .HasForeignKey(x => x.DoctorId);
            builder
                .Entity<DoctorSpecialty>()
                .HasOne<Specialty>(x => x.Specialty)
                .WithMany(x => x.DoctorSpecialties)
                .HasForeignKey(x => x.SpecialtyId)
                .OnDelete(DeleteBehavior.Restrict);
            builder
                .Entity<DoctorSpecialty>()
                .HasOne<User>(x => x.CreatedUser)
                .WithMany(x => x.CreatedUserDoctorSpecialties)
                .HasForeignKey(x => x.CreatedBy)
                .OnDelete(DeleteBehavior.Restrict);

            builder
                .Entity<DoctorSpecialty>()
                .HasOne<User>(x => x.ModifiedUser)
                .WithMany(x => x.ModifiedUserDoctorSpecialties)
                .HasForeignKey(x => x.ModifiedBy)
                .OnDelete(DeleteBehavior.Restrict);

            // Doctor services
            builder.Entity<DoctorService>().HasKey(sc => new { sc.Id });
            builder
                .Entity<DoctorService>()
                .HasOne<User>(x => x.Doctor)
                .WithMany(x => x.DoctorServices)
                .HasForeignKey(x => x.DoctorId);
            builder
                .Entity<DoctorService>()
                .HasOne<Service>(x => x.Service)
                .WithMany(x => x.DoctorServices)
                .HasForeignKey(x => x.ServiceId)
                .OnDelete(DeleteBehavior.Restrict);
            builder
                .Entity<DoctorService>()
                .HasOne<User>(x => x.CreatedUser)
                .WithMany(x => x.CreatedUserDoctorServices)
                .HasForeignKey(x => x.CreatedBy)
                .OnDelete(DeleteBehavior.Restrict);
            builder
                .Entity<DoctorService>()
                .HasOne<User>(x => x.ModifiedUser)
                .WithMany(x => x.ModifiedUserDoctorServices)
                .HasForeignKey(x => x.ModifiedBy)
                .OnDelete(DeleteBehavior.Restrict);

            builder
                .Entity<WebBanner>()
                .HasOne<User>(x => x.CreatedUser)
                .WithMany(x => x.CreatedUserWebBanners)
                .HasForeignKey(x => x.CreatedBy)
                .OnDelete(DeleteBehavior.Restrict);

            builder
                .Entity<WebBanner>()
                .HasOne<User>(x => x.ModifiedUser)
                .WithMany(x => x.ModifiedUserWebBanners)
                .HasForeignKey(x => x.ModifiedBy)
                .OnDelete(DeleteBehavior.Restrict);

            builder
                .Entity<WebMenu>()
                .HasOne<User>(x => x.CreatedUser)
                .WithMany(x => x.CreatedUserWebMenus)
                .HasForeignKey(x => x.CreatedBy)
                .OnDelete(DeleteBehavior.Restrict);

            builder
                .Entity<WebMenu>()
                .HasOne<User>(x => x.ModifiedUser)
                .WithMany(x => x.ModifiedUserWebMenus)
                .HasForeignKey(x => x.ModifiedBy)
                .OnDelete(DeleteBehavior.Restrict);

            // Doctor work hour
            builder.Entity<DoctorWorkHour>().HasKey(sc => new { sc.Id });
            builder
                .Entity<DoctorWorkHour>()
                .HasOne<User>(x => x.Doctor)
                .WithMany(x => x.DoctorWorkHours)
                .HasForeignKey(x => x.DoctorId);

            builder
                .Entity<DoctorWorkHour>()
                .HasOne<User>(x => x.CreatedUser)
                .WithMany(x => x.CreatedUserDoctorWorkHours)
                .HasForeignKey(x => x.CreatedBy)
                .OnDelete(DeleteBehavior.Restrict);
            builder
                .Entity<DoctorWorkHour>()
                .HasOne<User>(x => x.ModifiedUser)
                .WithMany(x => x.ModifiedUserDoctorWorkHours)
                .HasForeignKey(x => x.ModifiedBy)
                .OnDelete(DeleteBehavior.Restrict);

            // Patient
            builder.Entity<PatientBMI>().HasKey(sc => new { sc.Id });
            builder
                .Entity<PatientBMI>()
                .HasOne<User>(x => x.Patient)
                .WithMany(x => x.PatientBMIs)
                .HasForeignKey(x => x.PatientId);

            builder.Entity<PatientGlycemicIndex>().HasKey(sc => new { sc.Id });
            builder
                .Entity<PatientGlycemicIndex>()
                .HasOne<User>(x => x.Patient)
                .WithMany(x => x.PatientGlycemicIndexs)
                .HasForeignKey(x => x.PatientId);

            builder.Entity<PatientBloodPressure>().HasKey(sc => new { sc.Id });
            builder
                .Entity<PatientBloodPressure>()
                .HasOne<User>(x => x.Patient)
                .WithMany(x => x.PatientBloodPressures)
                .HasForeignKey(x => x.PatientId);

            // VNPay log
            builder.Entity<VNPayLog>().HasKey(sc => new { sc.Id });
            builder
                .Entity<VNPayLog>()
                .HasOne<User>(x => x.Patient)
                .WithMany(x => x.VNPayLogs)
                .HasForeignKey(x => x.PatientId);

            builder
                .Entity<VNPayLog>()
                .HasOne<User>(x => x.CreatedUser)
                .WithMany(x => x.CreatedUserVNPayLogs)
                .HasForeignKey(x => x.CreatedBy);

            builder
                .Entity<VNPayLog>()
                .HasOne<User>(x => x.ModifiedUser)
                .WithMany(x => x.ModifiedUserVNPayLogs)
                .HasForeignKey(x => x.ModifiedBy);

            // Sign group
            builder.Entity<SignGroup>().HasKey(sc => new { sc.Id });

            builder
                .Entity<SignGroup>()
                .HasOne(x => x.CreatedUser)
                .WithMany(x => x.CreatedUserSignGroups)
                .HasForeignKey(x => x.CreatedBy);

            builder
                .Entity<SignGroup>()
                .HasOne(x => x.ModifiedUser)
                .WithMany(x => x.ModifiedUserSignGroups)
                .HasForeignKey(x => x.ModifiedBy);

            // Sign template
            builder.Entity<SignTemplate>().HasKey(sc => new { sc.Id });

            builder
                .Entity<SignTemplate>()
                .HasOne(x => x.CreatedUser)
                .WithMany(x => x.CreatedUserSignTemplates)
                .HasForeignKey(x => x.CreatedBy);

            builder
                .Entity<SignTemplate>()
                .HasOne(x => x.ModifiedUser)
                .WithMany(x => x.ModifiedUserSignTemplates)
                .HasForeignKey(x => x.ModifiedBy);

            // Sign template user
            builder.Entity<SignTemplateSigner>().HasKey(sc => new { sc.Id });

            builder
                .Entity<SignTemplateSigner>()
                .HasOne(x => x.SignTemplate)
                .WithMany(x => x.Signers)
                .HasForeignKey(x => x.SignTemplateId);

            // Sign template department
            builder.Entity<SignTemplateDepartment>().HasKey(sc => new { sc.Id });

            builder
                .Entity<SignTemplateDepartment>()
                .HasOne(x => x.SignTemplate)
                .WithMany(x => x.Departments)
                .HasForeignKey(x => x.SignTemplateId);

            // Signature approval
            builder.Entity<SignatureApproval>().HasKey(sc => new { sc.Id });
            builder
                .Entity<SignatureApproval>()
                .HasOne(x => x.ModifiedUser)
                .WithMany(x => x.ModifiedUserSignatureApprovals)
                .HasForeignKey(x => x.ModifiedBy);
            builder
                .Entity<SignatureApproval>()
                .HasOne(x => x.CreatedUser)
                .WithMany(x => x.CreatedUserSignatureApprovals)
                .HasForeignKey(x => x.CreatedBy);

            // Sign approval - attach
            builder.Entity<SignatureApprovalAttach>().HasKey(sc => new { sc.Id });
            builder
               .Entity<SignatureApprovalAttach>()
               .HasOne(x => x.Approval)
               .WithMany(x => x.AttachFiles)
               .HasForeignKey(x => x.ApprovalId);

            // Sign approval - department
            builder.Entity<SignatureApprovalDepartment>().HasKey(sc => new { sc.Id });
            builder
               .Entity<SignatureApprovalDepartment>()
               .HasOne(x => x.Approval)
               .WithMany(x => x.Departments)
               .HasForeignKey(x => x.ApprovalId);

            // Sign approval - receiver
            builder.Entity<SignatureApprovalReceiver>().HasKey(sc => new { sc.Id });
            builder
               .Entity<SignatureApprovalReceiver>()
               .HasOne(x => x.Approval)
               .WithMany(x => x.Receivers)
               .HasForeignKey(x => x.ApprovalId);
            // Sign approval - signer
            builder.Entity<SignatureApprovalSigner>().HasKey(sc => new { sc.Id });
            builder
               .Entity<SignatureApprovalSigner>()
               .HasOne(x => x.Approval)
               .WithMany(x => x.Signers)
               .HasForeignKey(x => x.ApprovalId);
            SetUniqueForProperties(builder);
        }

        public static void SetUniqueForProperties(ModelBuilder builder)
        {
            builder.Entity<Role>(entity =>
            {
                entity.HasIndex(p => p.Name).IsUnique(true);
                entity.HasIndex(p => p.Code).IsUnique(true);
            });

            builder.Entity<User>(entity =>
            {
                entity.HasIndex(p => p.PhoneNumber).IsUnique(true);
                entity.HasIndex(p => p.UserCode).IsUnique(true);
                entity.HasIndex(p => p.Email).IsUnique(true);
                entity
                    .HasIndex(p => p.ProvinceId)
                    .IsUnique(false)
                    .HasFilter("[ProvinceId] IS NOT NULL");
                entity
                    .HasIndex(p => p.DistrictId)
                    .IsUnique(false)
                    .HasFilter("[DistrictId] IS NOT NULL");
                entity.HasIndex(p => p.WardId).IsUnique(false).HasFilter("[WardId] IS NOT NULL");
                entity
                    .HasIndex(p => p.BloodTypeId)
                    .IsUnique(false)
                    .HasFilter("[BloodTypeId] IS NOT NULL");
            });

            builder.Entity<Unit>(entity =>
            {
                entity.HasIndex(p => p.Name).IsUnique(true);
            });

            builder.Entity<UnitType>(entity =>
            {
                entity.HasIndex(p => p.Name).IsUnique(true);
            });
            builder.Entity<UnitReview>(entity =>
            {
                entity.HasIndex(p => p.CreationDate);
            });

            builder.Entity<Position>(entity =>
            {
                entity.HasIndex(p => p.Name).IsUnique(true);
                entity.HasIndex(p => p.Code).IsUnique(true);
            });

            builder.Entity<Department>(entity =>
            {
                entity.HasIndex(p => p.Name).IsUnique(true);
                entity.HasIndex(p => p.Code).IsUnique(true);
            });

            builder.Entity<DocumentFile>(entity =>
            {
                entity.HasIndex(p => p.StorageCode).IsUnique(true);
                entity.HasIndex(p => p.Name);

                entity.HasIndex(p => p.Code);
            });

            builder.Entity<DocumentType>(entity =>
            {
                entity.HasIndex(p => p.Name).IsUnique(true);
                entity.HasIndex(p => p.Code).IsUnique(true);
            });
            builder.Entity<IssuingAgency>(entity =>
            {
                entity.HasIndex(p => p.Name).IsUnique(true);
                entity.HasIndex(p => p.Code).IsUnique(true);
            });

            //Medical History
            builder.Entity<MedicalHistory>().HasKey(sc => new { sc.Id });
            builder
                .Entity<MedicalHistory>()
                .HasOne<User>(x => x.User)
                .WithMany(x => x.UserMedicalHistories)
                .HasForeignKey(x => x.UserId);
            builder.Entity<MedicalHistory>().HasKey(sc => new { sc.Id });
            builder
                .Entity<MedicalHistory>()
                .HasOne<User>(x => x.Patient)
                .WithMany(x => x.PatientMedicalHistories)
                .HasForeignKey(x => x.PatientId)
                .OnDelete(DeleteBehavior.Restrict);

            builder
                .Entity<MedicalHistory>()
                .HasOne<User>(x => x.CreatedUser)
                .WithMany(x => x.CreatedUserMedicalHistories)
                .HasForeignKey(x => x.CreatedBy)
                .OnDelete(DeleteBehavior.Restrict);

            builder
                .Entity<MedicalHistory>()
                .HasOne<User>(x => x.ModifiedUser)
                .WithMany(x => x.ModifiedUserMedicalHistories)
                .HasForeignKey(x => x.ModifiedBy)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<FileFolder>(entity =>
            {
                entity.HasIndex(p => p.Name).IsUnique(true);
                entity.HasIndex(p => p.Code).IsUnique(true);
            });

            builder.Entity<WorkSchedule>(entity =>
            {
                entity.HasIndex(p => p.Name);
            });

            builder.Entity<MeetingContent>(entity =>
            {
                entity.HasIndex(p => p.Name);
            });

            builder.Entity<AppConfig>(entity =>
            {
                entity.HasIndex(p => p.Code).IsUnique(true);
            });

            builder.Entity<Project>(entity =>
            {
                entity.HasIndex(p => p.Name);
            });
        }
    }
}
